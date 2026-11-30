using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter
{
    public abstract class FirmwareUpdateForGSMOrNBIoTMeterDLMSActivityTask : FirmwareUpdateBaseForDlmsActivityTask
    {
        protected new const int FirmwareUpdateDefaultTimeoutMsecs = 8000;

        protected NonMetrologicalFirmwareVersionForUniTSAttribute _attrNonMetrologicalFirmwareVersion;

        public FirmwareUpdateForGSMOrNBIoTMeterDLMSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            _attrNonMetrologicalFirmwareVersion = new NonMetrologicalFirmwareVersionForUniTSAttribute(Activity.Device);
        }

        protected enum FirmwareUpgradeStatus
        {
            EnableTransfer,
            InitiateTransfer,
            RetrieveFirstNonTransferredBlockNumber,
            RetrieveBlockSize,
            TransferImage,
            VerifyImage,
            GetImageTransferStatus,
            ActivateImage
        }

        protected abstract void ConnectTalkerByStep(FirmwareUpgradeStatus step);
        protected abstract void DisconnectTalkerByStep(FirmwareUpgradeStatus step);

        protected void PerformEnableTransferStep()
        {
            ConnectTalkerByStep(FirmwareUpgradeStatus.EnableTransfer);

            if (!CanPerform(ClientResources.GetResourceString("EnablingImageTransfer"), 0))
                throw new TaskCanceledException();

            _attrImageTransferEnabled.SetValue(true);

            IDeviceOperation opeTransferEnable = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_S);
            PerformOperation(opeTransferEnable, _attrImageTransferEnabled);

            if (opeTransferEnable.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferEnable.ResultDescription);

            DisconnectTalkerByStep(FirmwareUpgradeStatus.EnableTransfer);
        }

        protected void PerformInitiateTransferStep()
        {
            ConnectTalkerByStep(FirmwareUpgradeStatus.InitiateTransfer);

            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer"), 0))
                throw new TaskCanceledException();

            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;
            byte[] kdl = Activity.ValuesForWriting.FirmwareImageKDL.Value;
            byte[] hashTag = Activity.ValuesForWriting.FirmwareImageHashTag.Value;
            DateTime activationDate = Constants.GenesisDateTime;

            FileInfo fiImage = new FileInfo(imagePathFileName);
            DLMSImageTransferInitiateInfo imageInitiateInfo = new DLMSImageTransferInitiateInfo(kdl, hashTag, (uint)fiImage.Length, activationDate);
            _methImageTransferInitiate.SetValue(imageInitiateInfo);

            IDeviceOperation opeTransferInitiate = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_S);
            PerformOperation(opeTransferInitiate, _methImageTransferInitiate);

            if (opeTransferInitiate.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferInitiate.ResultDescription);

            DisconnectTalkerByStep(FirmwareUpgradeStatus.InitiateTransfer);
        }

        protected uint PerformRetrieveFirstNonTransferredBlockNumberStep()
        {
            ConnectTalkerByStep(FirmwareUpgradeStatus.RetrieveFirstNonTransferredBlockNumber);
            PerformRetrieveFirstNonTransferredBlockNumberOperation();
            DisconnectTalkerByStep(FirmwareUpgradeStatus.RetrieveFirstNonTransferredBlockNumber);
            return _attrImageFirstNotTransferredBlockNumber.Value;
        }

        protected int PerformRetrieveBlockSizeStep()
        {
            ConnectTalkerByStep(FirmwareUpgradeStatus.RetrieveBlockSize);
            PerformRetrieveBlockSizeOperation();
            DisconnectTalkerByStep(FirmwareUpgradeStatus.RetrieveBlockSize);
            return (int)_attrImageTransferBlockSize.Value;
        }

        protected void PerformTransferImageStep(int blockSize, uint nextBlockToBeSent)
        {
            ConnectTalkerByStep(FirmwareUpgradeStatus.TransferImage);
            PerformTransferImageOperations(blockSize, nextBlockToBeSent);
            DisconnectTalkerByStep(FirmwareUpgradeStatus.TransferImage);
        }

        protected void PerformVerifyStep()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyingImageTransfer"), 0))
                throw new TaskCanceledException();

            ConnectTalkerByStep(FirmwareUpgradeStatus.VerifyImage);

            IDeviceOperation opeTransferVerify = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_A);
            PerformOperation(opeTransferVerify, _methImageVerify);

            DisconnectTalkerByStep(FirmwareUpgradeStatus.VerifyImage);

            if (opeTransferVerify.Result != DeviceOperationResult.Successful
             && !(_methImageVerify.ValueException != null && _methImageVerify.ValueException.GetBaseException() is DLMSTemporaryException))
                throw new InvalidOperationException(opeTransferVerify.ResultDescription);
        }

        protected void PerformActivateImageStep()
        {
            ConnectTalkerByStep(FirmwareUpgradeStatus.ActivateImage);
            IDeviceOperation opeTransferActivate = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_A);
            PerformOperation(opeTransferActivate, _methImageActivation);
            DisconnectTalkerByStep(FirmwareUpgradeStatus.ActivateImage);

            if (opeTransferActivate.Result != DeviceOperationResult.Successful
             && !(_methImageActivation.ValueException != null && _methImageActivation.ValueException.GetBaseException() is DLMSTemporaryException))
                throw new InvalidOperationException(ClientResources.GetResourceString("ImageTransferResultActivationFailed"));
        }

        protected override void PerformImageTransfer()
        {
            uint nextBlockToBeSent = 0;

            if (Activity.ValuesForWriting.FirmwareOperation.Value == FirmwareOperations.FullUpgrade)
            {
                PerformEnableTransferStep();
                PerformInitiateTransferStep();
            }
            else
            {
                nextBlockToBeSent = PerformRetrieveFirstNonTransferredBlockNumberStep();
            }

            int blockSize = PerformRetrieveBlockSizeStep();

            PerformTransferImageStep(blockSize, nextBlockToBeSent);
        }

        protected override void PerformImageVerifyAndActivation()
        {
            PerformVerifyStep();

            int secondsToWait = 30;
            WaitWithProgress(secondsToWait, ClientResources.GetResourceString("WaitForImageVerification"));

            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.TransferStatusVerificationStarted;
            Func<bool> IsImageVerificationInProgress = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationStarted || transferStatus == FirmwareTransferStatus.Unknown;
            Func<bool> IsImageVerificationCompletedSuccessfull = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationSuccessful;
            Func<bool> IsImageVerificationFailed = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationFailed;
            Func<bool> IsImageActivationInProgress = () => transferStatus == FirmwareTransferStatus.TransferStatusActivationStarted;


            while (IsImageVerificationInProgress())
            {
                WaitWithProgress(secondsToWait, ClientResources.GetResourceString("WaitForImageVerification"));

                transferStatus = FirmwareTransferStatus.Unknown;
                try
                {
                    Adapter.ConnectTalkerWithIdentity(false, null);
                    transferStatus = PerformGetImageTransferStatusOperation();
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }
                catch (Exception)
                {
                }


                if (!IsImageVerificationInProgress())
                    break;
            }

            if (!IsImageActivationInProgress() && !IsImageVerificationFailed())
            {
                PerformActivateImageStep();
                //Considero terminato l'aggiornamento fw
            }
            else
            {
                if (IsImageVerificationFailed())
                {
                    throw new InvalidOperationException(ClientResources.GetResourceString("ImageTransferResultVerificationFailed"));
                }
                //Considero terminato l'aggiornamento fw
            }
        }

        protected override void PerformCheckResults()
        {
            //nothing to do here
        }

        private void PerformTransferImageOperations(int blockSize, uint nextBlockToBeSent)
        {
            bool previousIsProgressIndeterminate = IsProgressIndeterminate;
            try
            {
                IsProgressIndeterminate = false;
                string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;

                using (FileStream fsFirmware = new FileStream(imagePathFileName, FileMode.Open, FileAccess.Read))
                {
                    int totalBlocks = ((int)fsFirmware.Length / blockSize) + 1;

                    byte[] blockBuffer = new byte[blockSize];
                    int readBytesCount;

                    while ((readBytesCount = fsFirmware.Read(blockBuffer, 0, blockSize)) > 0)
                    {
                        int progress = (int)(nextBlockToBeSent + 1) * 100 / totalBlocks;
                        if (!CanPerform(string.Format(ClientResources.GetResourceString("TrasferringImageBlockMask"), nextBlockToBeSent + 1, totalBlocks), progress))
                            throw new TaskCanceledException();

                        byte[] bufferToBeSent;
                        if (readBytesCount == blockSize)
                            bufferToBeSent = blockBuffer;
                        else
                        {
                            bufferToBeSent = new byte[readBytesCount];
                            System.Buffer.BlockCopy(blockBuffer, 0, bufferToBeSent, 0, readBytesCount);
                        }

                        IDeviceOperation opeImageTransferBlock = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_S);

                        bool isBlockReceived = false;
                        _methImageTransferBlock.Value.BlockNumber = nextBlockToBeSent;
                        _methImageTransferBlock.Value.Block = bufferToBeSent;

                        while (!isBlockReceived)
                        {
                            PerformOperation(opeImageTransferBlock, _methImageTransferBlock);
                            isBlockReceived = opeImageTransferBlock.Result == DeviceOperationResult.Successful;
                            if (!isBlockReceived)
                            {
                                TULogger.WriteError("BLOCK {0}/{1} - {2}", (nextBlockToBeSent + 1), totalBlocks, _methImageTransferBlock.ValueException.Message);

                                PerformRetrieveFirstNonTransferredBlockNumberOperation();
                                uint deviceNextBlockToBeSent = _attrImageFirstNotTransferredBlockNumber.Value;

                                if (deviceNextBlockToBeSent == nextBlockToBeSent + 1)
                                    isBlockReceived = true; //E' stato comunque ricevuto quindi considero il trasferimento riuscito
                                else if (deviceNextBlockToBeSent != nextBlockToBeSent) //Non è stato ricevuto ma il conteggio non torna, termino la procedura
                                    throw _methImageTransferBlock.ValueException;
                            }
                        }

                        nextBlockToBeSent++;
                    }
                }
            }
            finally
            {
                IsProgressIndeterminate = previousIsProgressIndeterminate;
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
