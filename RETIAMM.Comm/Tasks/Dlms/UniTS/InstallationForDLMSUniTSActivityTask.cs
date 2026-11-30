using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Linq;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class InstallationForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public InstallationForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalkerWithIdentity(false, null);

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                if (Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                {
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                        throw new TaskCanceledException();

                    PerformChangeDeviceStatusToNormalOperation();
                }

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                if (Adapter.Device.Model.Supports(SequenceModelParam.SEQUENCE_COMMUNICATION_TEST_INSIDE_INSTALLATION_STRATEGY_DLMS_UNITS))
                {
                    TaskProgressRequestConfirmationEventArgs eProgressRequest = new TaskProgressRequestConfirmationEventArgs(1);
                    RequestConfirmation(eProgressRequest);
                    if (!eProgressRequest.CanContinue)
                        throw new TaskCanceledException();

                    ITask<Exception> sacCommunicationTest = DeviceActivityTaskFactory.CreateForCommunicationTestOrDefault(Activity, Adapter, false);
                    if (sacCommunicationTest != null)
                    {
                        if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                            throw new TaskCanceledException();

                        IsProgressIndeterminate = true;
                        bool mustDelay = Activity.CurrentSequence.Any(x => x.IsExecuted);
                        ITaskResult<Exception> resSacCommunication = ExecuteNested(sacCommunicationTest);
                    }
                }

                ITask<Exception> tAffiliation = Activity.ValuesForWriting.PM1AffiliationModality.Value == PM1AffiliationModality.ModoC
                                                ? DeviceActivityTaskFactory.CreateForAffiliationOrDefault(Activity, Adapter, false)
                                                : null;
                if (tAffiliation != null)
                {
                    IsProgressIndeterminate = true;
                    ExecuteNested(tAffiliation);
                }

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationType.RSD_A, true);

            PreparePendingOperation(DeviceOperationType.PDR_S, valuesForWriting.MeteringPointID.Value != device.MeteringPointID.Value);
            PreparePendingOperation(DeviceOperationType.DIS_S, valuesForWriting.Disco.Value != device.Disco.Value);
            PreparePendingOperation(DeviceOperationType.TZO_S, valuesForWriting.TimeZone.Value != device.TimeZone.Value);
            PreparePendingOperation(DeviceOperationType.DST_S, true);
            if (valuesForWriting.TimeZone.Value != null && valuesForWriting.TimeZone.Value.SupportsDLSBeginEndSettings())
            {
                IDeviceOperation opeDSS = PreparePendingOperation(DeviceOperationType.DSS_S, true);
                if (opeDSS != null)
                    opeDSS.IsCritical = false;
            }

            IDeviceOperation opeClock = PreparePendingOperation(DeviceOperationType.CLO_S, true);
            if (opeClock != null)
                opeClock.IsCritical = device.Status.Value == DeviceStatus.NotConfigured;

            PreparePendingOperation(DeviceOperationType.GAS_S, valuesForWriting.StartOfConventionalGasDay.Value.PackTimeHHmm() != device.StartOfConventionalGasDay.Value.PackTimeHHmm());

            PreparePendingOperation(DeviceOperationType.CAL_S, valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm()
                                                                || valuesForWriting.AwakeningTime2.Value.PackTimeHHmm() != device.AwakeningTime2.Value.PackTimeHHmm()
                                                                || valuesForWriting.AwakeningTime3.Value.PackTimeHHmm() != device.AwakeningTime3.Value.PackTimeHHmm()
                                                                || valuesForWriting.AwakeningTime4.Value.PackTimeHHmm() != device.AwakeningTime4.Value.PackTimeHHmm()
                                                                || valuesForWriting.WakeUpDurationMinutes.Value != device.WakeUpDurationMinutes.Value);

            PreparePendingOperation(DeviceOperationType.PS1_S, valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm()
                                   || valuesForWriting.AwakeningTime2.Value.PackTimeHHmm() != device.AwakeningTime2.Value.PackTimeHHmm()
                                   || valuesForWriting.AwakeningTime3.Value.PackTimeHHmm() != device.AwakeningTime3.Value.PackTimeHHmm()
                                   || valuesForWriting.AwakeningTime4.Value.PackTimeHHmm() != device.AwakeningTime4.Value.PackTimeHHmm()
                                   || valuesForWriting.PM1RandomAwakeningTime.Value.PackTimeHHmm() != device.PM1RandomAwakeningTime.Value.PackTimeHHmm()
                                   || valuesForWriting.PushSchedulerSettings1OnOpenedValve.Value != device.PushSchedulerSettings1OnOpenedValve.Value
                                   || valuesForWriting.PushSchedulerSettings2OnOpenedValve.Value != device.PushSchedulerSettings2OnOpenedValve.Value
                                   || valuesForWriting.PushSchedulerSettings3OnOpenedValve.Value != device.PushSchedulerSettings3OnOpenedValve.Value
                                   || valuesForWriting.PushSchedulerSettings4OnOpenedValve.Value != device.PushSchedulerSettings4OnOpenedValve.Value
                                   || valuesForWriting.PushSchedulerSettings1OnClosedValve.Value != device.PushSchedulerSettings1OnClosedValve.Value
                                   || valuesForWriting.PushSchedulerSettings2OnClosedValve.Value != device.PushSchedulerSettings2OnClosedValve.Value
                                   || valuesForWriting.PushSchedulerSettings3OnClosedValve.Value != device.PushSchedulerSettings3OnClosedValve.Value
                                   || valuesForWriting.PushSchedulerSettings4OnClosedValve.Value != device.PushSchedulerSettings4OnClosedValve.Value
                                   || valuesForWriting.PushSchedulerSettings1OnOrphanState.Value != device.PushSchedulerSettings1OnOrphanState.Value
                                   || valuesForWriting.PushSchedulerSettings2OnOrphanState.Value != device.PushSchedulerSettings2OnOrphanState.Value
                                   || valuesForWriting.PushSchedulerSettings3OnOrphanState.Value != device.PushSchedulerSettings3OnOrphanState.Value
                                   || valuesForWriting.PushSchedulerSettings4OnOrphanState.Value != device.PushSchedulerSettings4OnOrphanState.Value
                                   || valuesForWriting.PushSetupRandomisationStartIntervalOnOpenedValve.Value.PackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnOpenedValve.Value.PackTimeHHmm()
                                   || valuesForWriting.PushSetupRandomisationStartIntervalOnClosedValve.Value.PackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnClosedValve.Value.PackTimeHHmm()
                                   || valuesForWriting.PushSetupRandomisationStartIntervalOnOrphanState.Value.PackTimeHHmm() != device.PushSetupRandomisationStartIntervalOnOrphanState.Value.PackTimeHHmm());

            PreparePendingOperation(DeviceOperationType.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                                || valuesForWriting.Port.Value != device.Port.Value);

            valuesForWriting.SACCommunicationEnabled.SetValue(true);
            PreparePendingOperation(DeviceOperationType.CAS_S, valuesForWriting.SACCommunicationEnabled.Value != device.SACCommunicationEnabled.Value);

            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationType.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                               || valuesForWriting.Password.Value != device.Password.Value);
            PreparePendingOperation(DeviceOperationType.PLM_S, valuesForWriting.PLMN.Value != device.PLMN.Value);

            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            UniTSPM1NetworkStatusModeFlags rfFlag = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.RFMode, true);
            valuesForWriting.PM1NetworkStatus.SetValue(rfFlag);
            PreparePendingOperation(DeviceOperationType.MRF_A, device.PM1NetworkStatus.Value == null || (valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode)
                                                                != device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode)));

            IDeviceOperation opeDiag = PreparePendingOperation(DeviceOperationType.DCO_G, true);
            opeDiag.IsCritical = false;
        }

        private void PerformChangeDeviceStatusToNormalOperation()
        {
            IDeviceOperation opeSetStatus = Activity.CurrentSequence.Add(DeviceOperationType.SCN_A);

            OnProgressChanged(opeSetStatus.Description, 100);

            if (Activity.Device.Status.Value != DeviceStatus.Normal)
            {
                Activity.ValuesForWriting.Status.SetValue(DeviceStatus.Normal);
                DeviceStatusForUniTSMethod methDeviceStatus = new DeviceStatusForUniTSMethod(Activity.Device);
                PerformOperation(opeSetStatus, methDeviceStatus);
            }
            else
            {
                opeSetStatus.SetResultAsNotNecessary();
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
