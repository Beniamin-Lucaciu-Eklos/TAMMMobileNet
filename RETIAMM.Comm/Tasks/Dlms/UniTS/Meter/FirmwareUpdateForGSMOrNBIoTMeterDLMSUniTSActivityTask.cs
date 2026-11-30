using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter
{
    public class FirmwareUpdateForGSMOrNBIoTMeterDLMSUniTSActivityTask : FirmwareUpdateBaseForDlmsActivityTask
    {
        protected new const int FirmwareUpdateDefaultTimeoutMsecs = 8000;

        protected NonMetrologicalFirmwareVersionForUniTSAttribute _attrNonMetrologicalFirmwareVersion;

        public FirmwareUpdateForGSMOrNBIoTMeterDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
            _attrNonMetrologicalFirmwareVersion = new NonMetrologicalFirmwareVersionForUniTSAttribute(Activity.Device);
        }

        protected override void PerformImageTransfer()
        {
            uint nextBlockToBeSent = 0;

            try
            {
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

                    Adapter.ConnectTalkerWithIdentity(false, null);
                }
                else
                {
                    Adapter.ConnectTalkerWithIdentity(false, null);
                    PerformRetrieveFirstNonTransferredBlockNumberOperation();
                    nextBlockToBeSent = _attrImageFirstNotTransferredBlockNumber.Value;
                }

                //La lettura del block size deve avvenire in IM altrimenti, vedi Tiesse, rischiamo di leggere il block size sul TCP
                //A questo punto anche il tx a blocchi lo facciamo in IM
                PerformRetrieveBlockSizeOperation();
                int blockSize = (int)_attrImageTransferBlockSize.Value;

                TransferImage(blockSize, nextBlockToBeSent);
            }
            finally
            {
                Adapter.DisconnectTalker(Adapter.CurrentSettings);
            }
        }


        private void PerformVerify()
        {
            if (!CanPerform(ClientResources.GetResourceString("VerifyingImageTransfer"), 0))
                throw new TaskCanceledException();

            //Connessione
            Adapter.ConnectTalkerWithIdentity(false, null);


            //Invio verify

            IDeviceOperation opeTransferVerify = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_A);
            PerformOperation(opeTransferVerify, _methImageVerify);

            if (opeTransferVerify.Result != DeviceOperationResult.Successful
             && !(_methImageVerify.ValueException != null && _methImageVerify.ValueException.GetBaseException() is DLMSTemporaryException))
                throw new InvalidOperationException(opeTransferVerify.ResultDescription);

            //Disconnessione
            Adapter.DisconnectTalker(Adapter.CurrentSettings);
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


        protected override void PerformImageVerifyAndActivation()
        {

            PerformVerify();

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
                transferStatus = SafePerformGetImageTransferStatus();

                if (!IsImageVerificationInProgress())
                    break;

            }

            if (!IsImageActivationInProgress() && !IsImageVerificationFailed())
            {
                //Connessione , activate e disconnessione
                Adapter.ConnectTalkerWithIdentity(false, null);
                IDeviceOperation opeTransferActivate = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_A);
                PerformOperation(opeTransferActivate, _methImageActivation);
                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                if (opeTransferActivate.Result != DeviceOperationResult.Successful
                    && !(_methImageVerify.ValueException != null && _methImageVerify.ValueException.GetBaseException() is DLMSTemporaryException))
                    throw new InvalidOperationException(ClientResources.GetResourceString("ImageTransferResultActivationFailed"));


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


        private void InitiateTransfer()
        {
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

        protected override void PerformCheckResults()
        {
            //nothing to do here
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
