using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Methods.UniTS.Firmware;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Diagnostics;
using System.Globalization;
using System.IO.Ports;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms
{
    public abstract class FirmwareUpdateBaseForDlmsActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        protected const int FirmwareUpdateDefaultTimeoutMsecs = 15000;
        protected const int FirmwareUpdateDefaultRetries = 6;

        protected ImageTransferBlockSizeForUniTSAttribute _attrImageTransferBlockSize;
        protected ImageFirstNotTransferredBlockNumberForUniTSAttribute _attrImageFirstNotTransferredBlockNumber;
        protected ImageTransferEnabledForUniTSAttribute _attrImageTransferEnabled;
        protected ImageTransferInitiateForUniTSMethod _methImageTransferInitiate;
        protected ImageTransferBlockForUniTSMethod _methImageTransferBlock;
        protected ImageVerifyForUniTSMethod _methImageVerify;
        protected ImageActivationForUniTSMethod _methImageActivation;
        protected AutoConnectForUniTSMethod _methAutoConnect;

        public FirmwareUpdateBaseForDlmsActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            _attrImageTransferBlockSize = new ImageTransferBlockSizeForUniTSAttribute(Activity.Device);
            _attrImageFirstNotTransferredBlockNumber = new ImageFirstNotTransferredBlockNumberForUniTSAttribute(Activity.Device);
            _attrImageTransferEnabled = new ImageTransferEnabledForUniTSAttribute(Activity.Device);
            _methImageTransferInitiate = new ImageTransferInitiateForUniTSMethod(Activity.Device);
            _methImageTransferBlock = new ImageTransferBlockForUniTSMethod(Activity.Device);
            _methImageVerify = new ImageVerifyForUniTSMethod(Activity.Device);
            _methImageActivation = new ImageActivationForUniTSMethod(Activity.Device);
            _methAutoConnect = new AutoConnectForUniTSMethod(Activity.Device);
        }

        //TMBL [FW] ConnectTalkerByModality
        protected void ConnectTalkerByModality()
        {
            bool avoidPacketSegmentation = GetAvoidPacketSegmentation(Activity.Device);

            if (Activity.ValuesForWriting.FirmwareUpdateModality.Value == DeviceAssociationType.Management)
                Adapter.ConnectTalkerWithIdentity(DeviceAssociationType.Management, Activity.ValuesForWriting.FirmwareKeyC.Value.ToHexString(),
                                                  FirmwareUpdateDefaultTimeoutMsecs, FirmwareUpdateDefaultRetries,
                                                  StopBits.Two, false, false, null);

            else if (Activity.ValuesForWriting.FirmwareUpdateModality.Value == DeviceAssociationType.FirmwareUpdate)
                Adapter.ConnectTalkerWithIdentity(DeviceAssociationType.FirmwareUpdate, false, null);

            else
                Adapter.ConnectTalkerWithIdentity(DeviceAssociationType.InstallerMaintainer, StopBits.Two, false, avoidPacketSegmentation, null);
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            Activity.CurrentSequence.RemoveAll();

            IDeviceOperation opeTransfer = Activity.CurrentSequence.Add(DeviceOperationType.FBT_T);
            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                PerformImageTransfer();
                PerformImageVerifyAndActivation();
                PerformCheckResults();

                opeTransfer.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    opeTransfer.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }
                catch
                {
                    //intentionally empty
                }

                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(null, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        protected abstract void PerformImageTransfer();

        protected abstract void PerformImageVerifyAndActivation();

        protected abstract void PerformCheckResults();

        protected virtual void PerformRetrieveBlockSizeOperation()
        {
            IDeviceOperation opeGetBlockSize = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
            PerformOperation(opeGetBlockSize, _attrImageTransferBlockSize);

            if (opeGetBlockSize.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetBlockSize.ResultDescription);
            else
                Trace.WriteLine(string.Format("{0:yyyyMMdd hh:mm:ss} Acquire for {1}: {2}", DateTime.Now, _attrImageTransferBlockSize, "Successful"));
        }

        protected virtual void PerformRetrieveFirstNonTransferredBlockNumberOperation()
        {
            IDeviceOperation opeGetFirstNonTransferredBlockNumber = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
            PerformOperation(opeGetFirstNonTransferredBlockNumber, _attrImageFirstNotTransferredBlockNumber);

            if (opeGetFirstNonTransferredBlockNumber.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetFirstNonTransferredBlockNumber.ResultDescription);
        }

        protected virtual FirmwareTransferStatus PerformGetImageTransferStatusOperation()
        {
            IDeviceOperation opeGetStatus = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
            ImageTransferStatusForUniTSAttribute attrImageTransferStatus = new ImageTransferStatusForUniTSAttribute(Activity.Device);
            PerformOperation(opeGetStatus, attrImageTransferStatus);
            if (opeGetStatus.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetStatus.ResultDescription);

            return attrImageTransferStatus.Value;
        }

        //TMBL [FW] GetAvoidPacketSegmentation
        protected static bool GetAvoidPacketSegmentation(IDevice device)
        {
            bool avoidPacketSegmentation;
            int nonMetrologicFirmwareVersion = Convert.ToUInt16(device.NonMetrologicalFirmwareVersion.Value, CultureInfo.InvariantCulture);
            int metrologicFirmwareVersion = Convert.ToUInt16(device.MetrologicalFirmwareVersion.Value, CultureInfo.InvariantCulture);

            switch (device.Model.Name)
            {
                case DeviceModelNames.SAMGAS_RSE_GSM:
                    avoidPacketSegmentation = metrologicFirmwareVersion >= 303 && nonMetrologicFirmwareVersion >= 802;
                    break;

                case DeviceModelNames.SAMGAS_RSE_NBIOT:
                    avoidPacketSegmentation = metrologicFirmwareVersion >= 303 && nonMetrologicFirmwareVersion >= 1004;
                    break;

                case DeviceModelNames.SAMGAS_RSE_169:
                    avoidPacketSegmentation = metrologicFirmwareVersion >= 303 && nonMetrologicFirmwareVersion >= 902;
                    break;

                default:
                    avoidPacketSegmentation = false;
                    break;
            }

            return avoidPacketSegmentation;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
