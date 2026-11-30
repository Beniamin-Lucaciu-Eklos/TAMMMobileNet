using RETIAMM.Comm.Enigma;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Enigma.Layers;
using RETIAMM.Contracts.Devices;
using System.IO;
using RETIAMM.Comm.Enigma.Helpers;
using RETIAMM.Contracts.Devices.Enigma;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using RETIAMM.Common.Apm;
using System.Globalization;
using System.Threading;

namespace RETIAMM.Comm.Tasks.Enigma
{
    public class FirmwareUpdateForEnigmaActivityTask : DeviceActivityTaskBaseForEnigma<Exception>
    {
        public FirmwareUpdateForEnigmaActivityTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();
                _structuresExecution.Clear();
                _structuresExecution.IsEnabled = false;

                IDeviceOperation opeUpdate = null;
                try
                {
                    if (Activity.CurrentSequence.ID == SequenceModelParam.SEQUENCE_PREVIOUS_FIRMWARE_RESTORE)
                    {
                        opeUpdate = Activity.CurrentSequence.Add(DeviceOperationType.FWP_A);
                        if (!CanPerform(opeUpdate.Description, 0))
                            throw new TaskCanceledException();
                        RestorePreviousFirmwareVersion(opeUpdate);
                    }
                    else
                    {
                        opeUpdate = Activity.CurrentSequence.Add(DeviceOperationType.FBT_T);
                        if (!CanPerform(opeUpdate.Description, 0))
                            throw new TaskCanceledException();
                        UpgradeFirmware();
                    }

                    ConfirmUpgradeFirmwareResults(opeUpdate);
                }
                catch (Exception ex)
                {
                    if (opeUpdate != null)
                        opeUpdate.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<EnigmaSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void ConfirmUpgradeFirmwareResults(IDeviceOperation opeUpdate)
        {
            IsProgressIndeterminate = true;

            TaskProgressRequestConfirmationEventArgs eProgressRequest = new TaskProgressRequestConfirmationEventArgs((int)FirmwareTransferStatus.TransferStatusVerificationStarted);
            RequestConfirmation(eProgressRequest);
            if (!eProgressRequest.CanContinue)
                throw new TaskCanceledException();

            var taskRecover = new RecoverConnectionAndCheckFirmwareUpgradeResultsTask(Adapter, Activity);
            ITaskResult<Exception> resRecover = ExecuteNested(taskRecover);

            if (resRecover.Exception == null)
            {
                opeUpdate.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
            }
            else
            {
                string message = string.Concat(ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"),
                                                Environment.NewLine,
                                                ClientResources.GetResourceString("MessageEnigmaFirmwareUpgradeReconnectAndCheck"));
                opeUpdate.SetResult(DeviceOperationResult.Successful, true, message);
            }
        }

        private void UpgradeFirmware()
        {
            IsProgressIndeterminate = true;

            Adapter.ConnectTalker();
            try
            {
                ResetFirmwareUpload();
                StartFirmwareUpload();

                byte[] image = LoadAndNormalizeImage();
                UploadImage(image);

                string statusMessage = null;
                while (true)
                {
                    ReadUploadStatus(statusMessage);

                    var uploadStatus = Activity.Device.Enigma.FirmwareUploadStatus.Value;
                    statusMessage = ContractsResources.GetLocalizedDBDescription(uploadStatus);
                    Wait(1, statusMessage);

                    if (uploadStatus == FirmwareUploadStatus.UploadCompleted)
                        break;
                }

                ActivateFirmware();
            }
            finally
            {
                Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<EnigmaSettings>());
            }
        }

        private void ResetFirmwareUpload()
        {
            IsProgressIndeterminate = true;
            IDeviceOperation opeReset = CreateTemporarySequence().Add(DeviceOperationType.FWR_A);
            if (!CanPerform(opeReset.Description, 0))
                throw new TaskCanceledException();

            PerformOperation(opeReset);

            if (opeReset.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeReset.ResultDescription);
        }

        private void StartFirmwareUpload()
        {
            IsProgressIndeterminate = true;
            IDeviceOperation opeStart = CreateTemporarySequence().Add(DeviceOperationType.FIT_A);
            if (!CanPerform(opeStart.Description, 0))
                throw new TaskCanceledException();

            PerformOperation(opeStart);

            if (opeStart.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeStart.ResultDescription);
        }

        private byte[] LoadAndNormalizeImage()
        {
            byte[] image = File.ReadAllBytes(Activity.ValuesForWriting.FirmwareImagePathFileName.Value);
            byte[] normalizedImage = EnigmaHelper.NormalizeFirmwareImage(image);
            return normalizedImage;
        }

        private void UploadImage(byte[] image)
        {
            IsProgressIndeterminate = false;

            EnigmaFirmwareToBeUploaded ef = new EnigmaFirmwareToBeUploaded();
            Activity.ValuesForWriting.Enigma.FirmwareToBeUploaded.SetValue(ef);

            int pageSize = EnigmaHelper.FixedFirmwarePageLength;
            int totalPages = image.Length / pageSize;

            for (int i = 0; i < totalPages; i++)
            {
                int progress = (int)(i + 1) * 100 / totalPages;
                if (!CanPerform(string.Format(ClientResources.GetResourceString("TrasferringImageBlockMask"), i + 1, totalPages), progress))
                    throw new TaskCanceledException();

                ef.CurrentPageNumber++;
                ef.CurrentPage = image.Skip(i * pageSize).Take(pageSize).ToArray();

                IDeviceOperation opeUpload = CreateTemporarySequence().Add(DeviceOperationType.FBT_T);
                PerformOperation(opeUpload);
                if (opeUpload.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(opeUpload.ResultDescription);
            }
        }

        private void ActivateFirmware()
        {
            IsProgressIndeterminate = true;
            IDeviceOperation opeActivate = CreateTemporarySequence().Add(DeviceOperationType.FAI_A);
            if (!CanPerform(opeActivate.Description, 0))
                throw new TaskCanceledException();

            PerformOperation(opeActivate);

            if (opeActivate.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeActivate.ResultDescription);
        }

        private void RestorePreviousFirmwareVersion(IDeviceOperation opeRestore)
        {
            IsProgressIndeterminate = true;

            Adapter.ConnectTalker();
            try
            {
                if (!CanPerform(opeRestore.Description, 0))
                    throw new TaskCanceledException();

                PerformOperation(opeRestore);
            }
            finally
            {
                Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<EnigmaSettings>());
            }
        }

        private void ReadUploadStatus(string optionalMessage)
        {
            IsProgressIndeterminate = true;
            IDeviceOperation opeRead = CreateTemporarySequence().Add(DeviceOperationType.FWS_A);
            if (!CanPerform(optionalMessage ?? opeRead.Description, 0))
                throw new TaskCanceledException();

            PerformOperation(opeRead);

            if (opeRead.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeRead.ResultDescription);
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }

    public class RecoverConnectionAndCheckFirmwareUpgradeResultsTask : DeviceActivityTaskBaseForEnigma<Exception>
    {
        public RecoverConnectionAndCheckFirmwareUpgradeResultsTask(EnigmaDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                int count = 1;
                while (true)
                {
                    FirmwareCheckedSuccessfully = false;

                    string message = string.Concat(ClientResources.GetResourceString("MessageEnableBluetoothOnTheDevice"),
                                                    Environment.NewLine,
                                                    string.Format(ClientResources.GetResourceString("MessageConnectionAttemptMask"),
                                                                  count > 1 ? count.ToString(CultureInfo.InvariantCulture) : null));
                    if (!CanPerform(message, 0))
                        throw new TaskCanceledException();

                    int connectionTimeoutMsecs = 10000;

                    var work = new SimpleBackgroundWork(() =>
                    {
                        try
                        {
                            Adapter.ConnectTalker();

                            IDeviceOperation opeRead;

                            opeRead = CreateTemporarySequence().Add(DeviceOperationType.K60_G);
                            if (!CanPerform(message, 0))
                                throw new TaskCanceledException();

                            PerformOperation(opeRead);

                            if (opeRead.Result != DeviceOperationResult.Successful)
                                throw new InvalidOperationException(opeRead.ResultDescription);

                            opeRead = CreateTemporarySequence().Add(DeviceOperationType.FWS_A);
                            if (!CanPerform(message, 0))
                                throw new TaskCanceledException();

                            PerformOperation(opeRead);

                            if (opeRead.Result != DeviceOperationResult.Successful)
                                throw new InvalidOperationException(opeRead.ResultDescription);

                            FirmwareCheckedSuccessfully = true;
                        }
                        catch (DeviceComPortIOException)
                        {
                            int waitForBluetoothActivationByWindowsUserMsecs = 5000;
                            Thread.Sleep(waitForBluetoothActivationByWindowsUserMsecs);
                            throw;
                        }
                    }, connectionTimeoutMsecs);

                    work.Execute();

                    if (work.ExecutedWithoutErrors)
                    {
                        asyncResult.SetAsCompleted(null, false);
                        break;
                    }

                    if (Canceled)
                    {
                        asyncResult.SetAsCompleted(new TaskCanceledException(), false);
                        break;
                    }

                    count++;
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        public bool FirmwareCheckedSuccessfully { get; private set; }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}