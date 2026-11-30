using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class SacCommunicationTestForSamgasNBIoTGen2DLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private bool _mustDelay;
        private PP3StatusForUniTSSamgasRseNBIoTGen2Attribute _pp3Status;
        private PP3CellInfoForNBIoTUniTSAttribute _pp3CellInfo;

        private bool _isCritical;

        public SacCommunicationTestForSamgasNBIoTGen2DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp3Status = new PP3StatusForUniTSSamgasRseNBIoTGen2Attribute(Activity.Device);
            _pp3CellInfo = new PP3CellInfoForNBIoTUniTSAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        public override void Cancel(int millisecondsTimeout)
        {
            base.Cancel(millisecondsTimeout);
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationType.PSH_A);
            opeStartTest.AssignDescription(Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(DeviceOperationType.TCO_A));
            opeStartTest.IsCritical = _isCritical;
            try
            {
                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartComunicationTest"), 0))
                    throw new TaskCanceledException();

                if (_mustDelay)
                    WaitWithProgress(5, ClientResources.GetResourceString("StartComunicationTest"));

                Adapter.ConnectTalkerWithIdentity(false, null);

                try
                {
                    PerformOperation(opeStartTest);

                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    WaitWithProgress(this.Activity.Device.Model.CommunicationTestAfterWritingDelaySeconds, ClientResources.GetResourceString("CommunicationTestInProgress"));

                    if (opeStartTest.Result == DeviceOperationResult.Successful)
                    {
                        IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationType.COM_G);
                        ReadTestResults(opeCheckCommTest);
                        opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
                    }
                }
                finally
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    opeStartTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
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
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        private void ReadTestResults(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int? wakeUpDurationMin = this.Activity.Device.WakeUpDurationMinutes.Value;
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4 + 1)
                    : ((this.Activity.Device.Model.WakeUpDurationMinutes.HasValue ? this.Activity.Device.Model.WakeUpDurationMinutes.Value : 5) * 4 + 1);

                for (int i = 1; i < cycleCount; i++)
                {
                    this.Adapter.ConnectTalkerWithIdentity(false, null);
                    IDeviceOperation opeGetStatus = ReadStatus();
                    this.Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    DLMSPP3CustomStatus currentStatus = _pp3Status.CustomValue;
                    if (currentStatus == DLMSPP3CustomStatus.ErrorOfAccessCommunicationModule
                        || currentStatus == DLMSPP3CustomStatus.ErrorCommunicationModuleConfiguration
                        || currentStatus == DLMSPP3CustomStatus.InsufficientField
                        || currentStatus == DLMSPP3CustomStatus.NoNetworkConnection
                        || currentStatus == DLMSPP3CustomStatus.NoConnectionWithClient
                        || currentStatus == DLMSPP3CustomStatus.NoModemRegistrationResponse
                        || currentStatus == DLMSPP3CustomStatus.CallUnsuccessful
                        || currentStatus == DLMSPP3CustomStatus.ConfigurationError
                        || currentStatus == DLMSPP3CustomStatus.SIMNotPresent
                        || currentStatus == DLMSPP3CustomStatus.WrongSIMPIN
                        || currentStatus == DLMSPP3CustomStatus.WrongCCID)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, opeGetStatus.ResultDescription);
                        break;
                    }
                    else if (currentStatus == DLMSPP3CustomStatus.CallSuccessful)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, opeGetStatus.ResultDescription, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                        break;
                    }
                    else
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
                    }

                    IsProgressIndeterminate = true;
                    Wait(13, waitMessage);
                }
            }
            catch (TaskCanceledException)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
            }
        }

        private IDeviceOperation ReadStatus()
        {
            IsProgressIndeterminate = false;
            OnProgressChanged(ClientResources.GetResourceString("VerifyInProgress"), 20);

            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, RETIAMM.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_pp3Status.CustomValue));

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationType.GSM_G);
            if (!CanPerform(getGsmInfoMessage(), 30))
            {
                throw new TaskCanceledException();
            }

            PerformOperation(opeGetStatus, _pp3Status);
            OnProgressChanged(getGsmInfoMessage(), 50);

            DLMSPP3CustomStatus currentStatus = _pp3Status.CustomValue;

            if (currentStatus != DLMSPP3CustomStatus.CallInProgress)
            {
                IDeviceOperation opeGetCellInfo = sequence.Add(DeviceOperationType.GSM_G);
                if (!CanPerform(getGsmInfoMessage(), 70))
                {
                    throw new TaskCanceledException();
                }
                PerformOperation(opeGetCellInfo, _pp3CellInfo);
                OnProgressChanged(getGsmInfoMessage(), 100);
            }

            opeGetStatus.ResultDescription = getGsmInfoMessage();

            Wait(2, getGsmInfoMessage());

            return opeGetStatus;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}