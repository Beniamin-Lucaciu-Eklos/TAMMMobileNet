using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Extensions;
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
    public class FirmwareUpdateForSamgasGSMDLMSUniTSActivityTask : FirmwareUpdateBaseForDlmsActivityTask
    {
        protected new const int FirmwareUpdateDefaultTimeoutMsecs = 8000;

        protected NonMetrologicalFirmwareVersionForUniTSAttribute _attrNonMetrologicalFirmwareVersion;

        private FileStream _fsFirmware;

        public FirmwareUpdateForSamgasGSMDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            _attrNonMetrologicalFirmwareVersion = new NonMetrologicalFirmwareVersionForUniTSAttribute(Activity.Device);
        }

        //TMBL [FW] GSM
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

        private FirmwareTransferStatus PerformVerifyAndCheckResult()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyingImageTransfer"), 0))
                throw new TaskCanceledException();

            //Connessione
            Adapter.ConnectTalkerWithIdentity(false, null);

            //Verifica FW Non Metrologico
            if (Activity.Device.NonMetrologicalFirmwareVersion.Value.IsNullOrEmpty())
            {
                IDeviceOperation opeNonMetrologicalFWVersion = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                PerformOperation(opeNonMetrologicalFWVersion, _attrNonMetrologicalFirmwareVersion);
            }

            int nonMetrologicalFWVersion = 0;
            if (!int.TryParse(Activity.Device.NonMetrologicalFirmwareVersion.Value, out nonMetrologicalFWVersion))
            {
                nonMetrologicalFWVersion = 0;
                TULogger.WriteError("Aggiornamento FW SAMGAS GSM: versione non metrologica sconosciuta, considerata LNR<0128");
            }

            //Invio verify

            IDeviceOperation opeTransferVerify = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_A);
            PerformOperation(opeTransferVerify, _methImageVerify);

            if (opeTransferVerify.Result != DeviceOperationResult.Successful
             && !(_methImageVerify.ValueException != null && _methImageVerify.ValueException.GetBaseException() is DLMSTemporaryException))
                throw new InvalidOperationException(opeTransferVerify.ResultDescription);

            //Disconnessione
            Adapter.DisconnectTalker(Adapter.CurrentSettings);


            //Attesa 6-12 min a seconda della versione fw
            int secondsToWait = nonMetrologicalFWVersion < 128 ? 12 * 60 : 6 * 60;
            WaitWithProgress(secondsToWait, ClientResources.GetResourceString("WaitForImageVerification"));

            TaskProgressRequestConfirmationEventArgs eProgressRequest = new TaskProgressRequestConfirmationEventArgs((int)FirmwareTransferStatus.TransferStatusVerificationStarted);
            RequestConfirmation(eProgressRequest);
            if (!eProgressRequest.CanContinue)
                throw new TaskCanceledException();

            //Lettura stato verifica
            return SafePerformGetImageTransferStatus();
        }

        private FirmwareTransferStatus SafePerformGetImageTransferStatus()
        {
            //Connessione , lettura stato verifica e disconnessione
            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.Unknown;
            try
            {
                Adapter.ConnectTalkerWithIdentity(false, null);
                transferStatus = PerformGetImageTransferStatusOperation();
                Adapter.DisconnectTalker(Adapter.CurrentSettings);
            }
            catch (Exception) { }

            return transferStatus;
        }

        private FirmwareTransferStatus PerformSacCommTestAndCheckVerifyResult()
        {
            Adapter.ConnectTalkerWithIdentity(false, null);
            IDeviceOperation opeAutoConnect = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_A);
            PerformOperation(opeAutoConnect, _methAutoConnect);
            Adapter.DisconnectTalker(Adapter.CurrentSettings);
            WaitWithProgress(5 * 60, ClientResources.GetResourceString("WaitForImageVerification"));

            TaskProgressRequestConfirmationEventArgs eProgressRequest = new TaskProgressRequestConfirmationEventArgs((int)FirmwareTransferStatus.TransferStatusVerificationStarted);
            RequestConfirmation(eProgressRequest);
            if (!eProgressRequest.CanContinue)
                throw new TaskCanceledException();

            return SafePerformGetImageTransferStatus();
        }

        protected override void PerformImageVerifyAndActivation()
        {
            FirmwareTransferStatus transferStatus = FirmwareTransferStatus.Unknown;

            Func<bool> IsImageVerificationInProgress = () => transferStatus == FirmwareTransferStatus.TransferStatusVerificationStarted || transferStatus == FirmwareTransferStatus.Unknown;

            for (int verifyCounter = 0; verifyCounter < 3; verifyCounter++)
            {
                transferStatus = PerformVerifyAndCheckResult();

                if (IsImageVerificationInProgress())
                {
                    for (int statusCounter = 0; statusCounter < 3; statusCounter++)
                    {
                        WaitWithProgress(45, ClientResources.GetResourceString("WaitForImageVerification"));
                        transferStatus = SafePerformGetImageTransferStatus();

                        if (!IsImageVerificationInProgress())
                            break;
                    }
                }

                if (IsImageVerificationInProgress())
                    //Si tenta pure la strada del test di comunicazione per vedere se così effettua la verifica
                    transferStatus = PerformSacCommTestAndCheckVerifyResult();

                if (!IsImageVerificationInProgress())
                    break;
            }

            switch (transferStatus)
            {
                case FirmwareTransferStatus.TransferStatusVerificationSuccessful:
                    if (!CanPerform(ClientResources.GetResourceString("ActivatingImageTransfer"), 0))
                        throw new TaskCanceledException();

                    //Connessione , activate e disconnessione
                    Adapter.ConnectTalkerWithIdentity(false, null);
                    IDeviceOperation opeTransferActivate = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_A);
                    PerformOperation(opeTransferActivate, _methImageActivation);
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    break;

                case FirmwareTransferStatus.TransferStatusActivationStarted:
                case FirmwareTransferStatus.TransferStatusActivationSuccessful:
                    //Lo consideraiamo ok, in realtà non dovrebbe mai entrarci ma da Digicom ci attendiamo di tutto
                    break;

                default:
                    throw new InvalidOperationException(ClientResources.GetResourceString("OperationTimeout"));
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

        private bool IsSamgasGSMWithDigicomFw()
        {
            int fw = 0;
            Int32.TryParse(Activity.Device.NonMetrologicalFirmwareVersion.Value, out fw);
            return fw < 301;
        }

        private void InitiateTransfer()
        {
            if (!CanPerform(ClientResources.GetResourceString("InitiatingImageTransfer"), 0))
                throw new TaskCanceledException();

            string imagePathFileName = Activity.ValuesForWriting.FirmwareImagePathFileName.Value;
            byte[] kdl = Activity.ValuesForWriting.FirmwareImageKDL.Value;
            byte[] hashTag = Activity.ValuesForWriting.FirmwareImageHashTag.Value;
            DateTime activationDate = IsSamgasGSMWithDigicomFw() ? Constants.SamgasWithDigicomFwGenesisDateTime : Constants.SamgasWithFiorentiniFwGenesisDateTime;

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

                using (_fsFirmware = new FileStream(imagePathFileName, FileMode.Open, FileAccess.Read))
                {
                    int totalBlocks = ((int)_fsFirmware.Length / blockSize) + 1;

                    byte[] blockBuffer = new byte[blockSize];
                    int readBytesCount;

                    while ((readBytesCount = _fsFirmware.Read(blockBuffer, 0, blockSize)) > 0)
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

        public override void Cancel(int timeoutMsecs)
        {
            try
            {
                if (_fsFirmware != null)
                {
                    //_fsFirmware.Close();
                    //_fsFirmware.Dispose();
                }
            }
            catch
            {
            }

            base.Cancel(timeoutMsecs);
        }

        protected override void PerformCheckResults()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}