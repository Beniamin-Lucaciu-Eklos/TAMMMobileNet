using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter;
using RETIAMM.Contracts.WorkOrder;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Tasks.Dlms.LLSCP.Janz
{
    public class FirmwareUpdateForJanzActivityTask : FirmwareUpdateForGSMOrNBIoTMeterDLMSActivityTask
    {
        public FirmwareUpdateForJanzActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            Activity.ValuesForWriting.FirmwareUpdateModality.Value = Contracts.Devices.DeviceAssociationType.FirmwareUpdate;
        }

        protected override void PerformImageVerifyAndActivation()
        {
            PerformVerifyStep();

            int secondsToWait = 10;
            WaitWithProgress(secondsToWait, ClientResources.GetResourceString("WaitForImageVerification"));

            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.TransferStatusVerificationStarted;
            Func<bool> isImageVerificationInProgress = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationStarted || transferStatus == FirmwareTransferStatus.Unknown;
            Func<bool> isImageVerificationCompletedSuccessful = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationSuccessful;
            Func<bool> isImageVerificationFailed = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationFailed;
            Func<bool> isImageActivationInProgress = () => transferStatus == FirmwareTransferStatus.TransferStatusActivationStarted;

            while (isImageVerificationInProgress())
            {
                WaitWithProgress(secondsToWait, ClientResources.GetResourceString("WaitForImageVerification"));

                transferStatus = FirmwareTransferStatus.Unknown;
                try
                {
                    ConnectTalkerByStep(FirmwareUpgradeStatus.VerifyImage);
                    transferStatus = PerformGetImageTransferStatusOperation();
                    DisconnectTalkerByStep(FirmwareUpgradeStatus.VerifyImage);
                }
                catch (Exception)
                {
                    //ignore the error, retry...
                }

                if (!isImageVerificationInProgress())
                    break;
            }

            if (!isImageActivationInProgress() && !isImageVerificationFailed())
            {
                PerformActivateImageStep();
            }
            else
            {
                if (isImageVerificationFailed())
                {
                    throw new InvalidOperationException(ClientResources.GetResourceString("ImageTransferResultVerificationFailed"));
                }
            }
        }

        protected override void ConnectTalkerByStep(FirmwareUpgradeStatus step)
        {
            switch (step)
            {
                case FirmwareUpgradeStatus.InitiateTransfer:
                case FirmwareUpgradeStatus.RetrieveBlockSize:
                case FirmwareUpgradeStatus.TransferImage:
                    break;

                default:
                    ConnectTalkerByModality();
                    break;
            }
        }

        protected override void DisconnectTalkerByStep(FirmwareUpgradeStatus step)
        {
            switch (step)
            {
                case FirmwareUpgradeStatus.EnableTransfer:
                case FirmwareUpgradeStatus.InitiateTransfer:
                case FirmwareUpgradeStatus.RetrieveBlockSize:
                    break;

                default:
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                    break;
            }
        }
    }
}