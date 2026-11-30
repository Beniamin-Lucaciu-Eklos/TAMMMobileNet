using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSiconia.Communication;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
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
    public class SacCommunicationTestForSamgasNBIoTGen3DLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private bool _mustDelay;
        private GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute _gsmDiagnosticStatus;
        private MonitoringCommunicationDataForUniTS12Attribute _monitoringCommData;
        private bool _isCritical;

        public SacCommunicationTestForSamgasNBIoTGen3DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _gsmDiagnosticStatus = new GSMDiagnosticStatusForUniTSSamgasNBIoTGen3Attribute(Activity.Device);
            _monitoringCommData = new MonitoringCommunicationDataForUniTS12Attribute(Activity.Device);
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
            IDeviceOperation opeTestConfig = CreateTemporarySequence().Add(DeviceOperationType.TCO_S);
            opeTestConfig.AssignDescription(Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(DeviceOperationType.TCO_S));
            opeTestConfig.IsCritical = false;

            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationType.TCO_A);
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
                    PerformOperation(opeTestConfig);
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
                int cycleCount = wakeUpDurationMin.HasValue ? (wakeUpDurationMin.Value * 4)
                    : ((this.Activity.Device.Model.WakeUpDurationMinutes.HasValue ? this.Activity.Device.Model.WakeUpDurationMinutes.Value : 3) * 4);

                for (int i = 1; i < cycleCount; i++)
                {
                    this.Adapter.ConnectTalkerWithIdentity(false, null);
                    IDeviceOperation opeGetStatus = ReadStatus();
                    this.Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    DLMSPP3CustomStatus currentStatus = _gsmDiagnosticStatus.CustomValue;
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
            string description = ClientResources.GetResourceString("VerifyInProgress");

            IsProgressIndeterminate = false;
            OnProgressChanged(description, 20);
            
            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationType.COM_G);
            if (!CanPerform(description, 30))
            {
                throw new TaskCanceledException();
            }

            if (!RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                PerformOperation(opeGetStatus, _monitoringCommData);
                OnProgressChanged(description, 50);

                PerformOperation(opeGetStatus, _gsmDiagnosticStatus);
                OnProgressChanged(description, 80);

                DLMSPP3CustomStatus currentStatus = _gsmDiagnosticStatus.CustomValue;

                if (currentStatus != DLMSPP3CustomStatus.CallInProgress)
                {
                    OnProgressChanged(description, 100);
                }

                string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
                Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_gsmDiagnosticStatus.CustomValue));

                string resultDescription = getGsmInfoMessage();

                opeGetStatus.ResultDescription = resultDescription;

                Wait(2, resultDescription);
            }
            else
            {
                _monitoringCommData.SetValue(new DLMSMonitoringCommDataParameters
                {
                    NumberOfActivations = 363,
                    TotalTimeOfActivity = 2
                });

                _gsmDiagnosticStatus.SetValue(DLMSSamgasGSMDiasticCustomStatus.TransmissionSessionCompletedAndPSMActive);

                string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
                opeGetStatus.ResultDescription = string.Format(gsmStatusInfoMask, Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_gsmDiagnosticStatus.CustomValue));

                Wait(2, opeGetStatus.ResultDescription);
            }

            return opeGetStatus;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}