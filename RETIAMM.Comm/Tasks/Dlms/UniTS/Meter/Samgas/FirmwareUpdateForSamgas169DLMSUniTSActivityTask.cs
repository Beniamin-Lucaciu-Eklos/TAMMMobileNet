using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.IO;
using System.IO.Ports;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.Samgas
{
    public class FirmwareUpdateForSamgas169DLMSUniTSActivityTask : FirmwareUpdateBaseForDlmsActivityTask
    {
        protected new const int FirmwareUpdateDefaultTimeoutMsecs = 8000;
        protected new const int FirmwareUpdateDefaultRetries = 3;

        public FirmwareUpdateForSamgas169DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void PerformImageTransfer()
        {
            uint nextBlockToBeSent = 0;

            try
            {
                bool avoidPacketSegmentation = GetAvoidPacketSegmentation(Activity.Device);

                if (Activity.ValuesForWriting.FirmwareOperation.Value == FirmwareOperations.FullUpgrade)
                {
                    if (Activity.ValuesForWriting.FirmwareUpdateModality.Value == DeviceAssociationType.Management)
                    {
                        ConnectTalkerByModality();
                        EnableTransfer();
                        InitiateTransfer();
                    }
                    else
                    {
                        EnableAndInitiateTransferByPreProtected();
                    }

                    Adapter.ConnectTalkerWithIdentity(DeviceAssociationType.InstallerMaintainer, StopBits.Two, false, avoidPacketSegmentation, null);
                }
                else
                {
                    Adapter.ConnectTalkerWithIdentity(DeviceAssociationType.InstallerMaintainer, StopBits.Two, false, avoidPacketSegmentation, null);
                    PerformRetrieveFirstNonTransferredBlockNumberOperation();
                    nextBlockToBeSent = _attrImageFirstNotTransferredBlockNumber.Value;
                }

                PerformRetrieveBlockSizeOperation();
                int blockSize = (int)_attrImageTransferBlockSize.Value;

                TransferImage(blockSize, nextBlockToBeSent);
            }
            finally
            {
                Adapter.DisconnectTalker(Adapter.CurrentSettings);
            }
        }

        private void EnableTransfer()
        {
            if (!CanPerform(ClientResources.GetResourceString("EnablingImageTransfer"), 0))
                throw new TaskCanceledException();

            _attrImageTransferEnabled.SetValue(true);

            IDeviceOperation opeTransferEnable = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_S);
            PerformOperation(opeTransferEnable, _attrImageTransferEnabled);

            if (opeTransferEnable.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferEnable.ResultDescription);
        }

        private bool IsSamgas169WithDigicomFw()
        {
            int fw = 0;
            Int32.TryParse(Activity.Device.NonMetrologicalFirmwareVersion.Value, out fw);
            return fw < 400;
        }

        private void InitiateTransfer()
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer"), 0))
                throw new TaskCanceledException();

            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;
            byte[] kdl = Activity.ValuesForWriting.FirmwareImageKDL.Value;
            byte[] hashTag = Activity.ValuesForWriting.FirmwareImageHashTag.Value;
            DateTime activationDate = IsSamgas169WithDigicomFw() ? Constants.SamgasWithDigicomFwGenesisDateTime : Constants.SamgasWithFiorentiniFwGenesisDateTime;

            FileInfo fiImage = new FileInfo(imagePathFileName);
            DLMSImageTransferInitiateInfo imageInitiateInfo = new DLMSImageTransferInitiateInfo(kdl, hashTag, (uint)fiImage.Length, activationDate);
            _methImageTransferInitiate.SetValue(imageInitiateInfo);

            IDeviceOperation opeTransferInitiate = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_S);
            PerformOperation(opeTransferInitiate, _methImageTransferInitiate);

            if (opeTransferInitiate.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeTransferInitiate.ResultDescription);
        }

        private void EnableAndInitiateTransferByPreProtected()
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer"), 0))
                throw new TaskCanceledException();

            HDLCTalker talker = null;
            var physicalSettings = new PhysicalConnectionSettings(() => Adapter.GetModelBaudRate(), () => StopBits.Two, () => Handshake.None);
            HDLCSettings settings = new HDLCSettings(Activity.Device, DeviceAssociationType.Management,
                                                        FirmwareUpdateDefaultTimeoutMsecs, FirmwareUpdateDefaultRetries,
                                                        physicalSettings);
            try
            {
                talker = new HDLCTalker(Adapter.PhysicalConnectionCreator);
                talker.Connect(settings, Adapter.Device);

                foreach (var message in Activity.ValuesForWriting.FirmwareInitiatePreProtectedMessages.Value)
                {
                    if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer"), 0))
                        throw new TaskCanceledException();

                    HDLCRawField fld = new HDLCRawField();
                    fld.SetValue(message.CommandWithoutAddress());
                    ITaskResult<HDLCRawField[]> result = talker.Write(settings, Adapter.Device, fld);
                    if (fld.HasValueException)
                        throw fld.ValueException;
                }
            }
            finally
            {
                if (talker != null)
                    talker.Disconnect(settings, null);
            }
        }

        private void TransferImage(int blockSize, uint nextBlockToBeSent)
        {
            bool previousIsProgressIndeterminate = IsProgressIndeterminate;
            try
            {
                IsProgressIndeterminate = false;
                string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;

                using (FileStream fsFirmware = new FileStream(imagePathFileName, FileMode.Open, FileAccess.Read))
                {
                    int totalBlocks = (int)fsFirmware.Length / blockSize;
                    totalBlocks = (int)fsFirmware.Length % blockSize > 0 ? totalBlocks + 1 : totalBlocks;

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

        protected override void PerformImageVerifyAndActivation()
        {
            //nothing to do here
        }

        protected override void PerformCheckResults()
        {
            if (!CanPerform(ClientResources.GetResourceString("CheckingImageTransferResult"), 0))
                throw new TaskCanceledException();

            bool isDeviceNotResponding = false;
            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.Unknown;
            try
            {
                Adapter.ConnectTalkerWithIdentity(false, null);
                transferStatus = PerformGetImageTransferStatusOperation();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                isDeviceNotResponding = true;
            }

            if (!isDeviceNotResponding)
            {
                switch (transferStatus)
                {
                    case FirmwareTransferStatus.TransferStatusTransferInitiatedAndAllBlockSent:
                    case FirmwareTransferStatus.TransferStatusVerificationStarted:
                    case FirmwareTransferStatus.TransferStatusVerificationSuccessful:
                    case FirmwareTransferStatus.TransferStatusActivationStarted:
                    case FirmwareTransferStatus.TransferStatusActivationSuccessful:
                        break;

                    default:
                        throw new InvalidOperationException(ClientResources.GetResourceString("OperationTimeout"));
                }
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}