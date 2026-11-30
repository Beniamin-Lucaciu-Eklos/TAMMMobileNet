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
    public class SacCommunicationTestForSiconiaNBIoDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private bool _mustDelay;
        private PP4NetworkStatusUniTSAttribute _pp4NetworkStatus;
        private MonitoringCommunicationDataForUniTS12Attribute _monitoringCommData;

        private bool _isCritical;

        public SacCommunicationTestForSiconiaNBIoDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pp4NetworkStatus = new PP4NetworkStatusUniTSAttribute(Activity.Device);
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
                string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
                Func<DLMSPP3CustomStatus, string> getGsmInfoMessage = (status) => string.Format(gsmStatusInfoMask, RETIAMM.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(status));

                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int cycleCount = 20;
                uint actualModemTotalTimeOfActivity = 0;
                uint prevModemTotalTimeOfActivity = 0;
                bool timeout = false;

                for (int i = 1; i < cycleCount; i++)
                {
                    this.Adapter.ConnectTalkerWithIdentity(false, null);
                    ReadStatus();
                    this.Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    UniTSPP4NetworkStatusModeFlags currentPP4NetworkStatus = _pp4NetworkStatus.Value;
                    DLMSMonitoringCommDataParameters currentCommData = _monitoringCommData.Value;

                    actualModemTotalTimeOfActivity = currentCommData.TotalTimeOfActivity;

                    if (i > 1 && actualModemTotalTimeOfActivity == prevModemTotalTimeOfActivity)
                    {
                        if (currentPP4NetworkStatus.GetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout))
                        {
                            opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, getGsmInfoMessage(DLMSPP3CustomStatus.CallUnsuccessful));
                            break;
                        }
                        else
                        {
                            opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, getGsmInfoMessage(DLMSPP3CustomStatus.CallSuccessful), ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                            break;
                        }
                    }
                    
                    IsProgressIndeterminate = true;
                    Wait(13, waitMessage);

                    if (i == cycleCount - 1)
                    {
                        timeout = true;
                        break;
                    }

                    prevModemTotalTimeOfActivity = actualModemTotalTimeOfActivity;
                }

                if (timeout)
                    opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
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

        private void ReadStatus()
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
                PerformOperation(opeGetStatus, _pp4NetworkStatus);
                OnProgressChanged(description, 50);

                sequence = CreateTemporarySequence();

                opeGetStatus = sequence.Add(DeviceOperationType.COM_G);
                if (!CanPerform(description, 70))
                {
                    throw new TaskCanceledException();
                }

                PerformOperation(opeGetStatus, _monitoringCommData);
                OnProgressChanged(description, 100);

                Wait(2, description);
            }
            else
            {
                _monitoringCommData.SetValue(new DLMSMonitoringCommDataParameters
                {
                    NumberOfActivations = 363,
                    TotalTimeOfActivity = 2
                });

                var pp4NetworkFlags = new UniTSPP4NetworkStatusModeFlags();
                pp4NetworkFlags.SetFlag(UniTSPP4NetworkStatusMode.CommunicationTimeout, false);
                _pp4NetworkStatus.SetValue(pp4NetworkFlags);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
