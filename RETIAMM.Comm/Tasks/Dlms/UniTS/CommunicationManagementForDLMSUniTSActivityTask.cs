using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class CommunicationManagementForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public CommunicationManagementForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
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

            bool enableSacCommunicationNeeded = false;

            IDeviceOperation opeSacComm = PreparePendingOperation(DeviceOperationType.CAS_S, valuesForWriting.SACCommunicationEnabled.IsValid && valuesForWriting.SACCommunicationEnabled.Value != device.SACCommunicationEnabled.Value);
            enableSacCommunicationNeeded = opeSacComm != null;

            PreparePendingOperation(DeviceOperationType.CAL_S, enableSacCommunicationNeeded
                && (valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime2.Value.PackTimeHHmm() != device.AwakeningTime2.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime3.Value.PackTimeHHmm() != device.AwakeningTime3.Value.PackTimeHHmm()
                || valuesForWriting.AwakeningTime4.Value.PackTimeHHmm() != device.AwakeningTime4.Value.PackTimeHHmm())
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

            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);

            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);
            PreparePendingOperation(DeviceOperationType.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);
            PreparePendingOperation(DeviceOperationType.PLM_S, valuesForWriting.PLMN.Value != device.PLMN.Value);

            bool planNeeded = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan.Value, device.PhysicalChannelInformationPlan.Value);
            bool plan2Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan2.Value, device.PhysicalChannelInformationPlan2.Value);
            bool plan3Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan3.Value, device.PhysicalChannelInformationPlan3.Value);
            bool plan4Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan4.Value, device.PhysicalChannelInformationPlan4.Value);
            bool plan5Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan5.Value, device.PhysicalChannelInformationPlan5.Value);
            bool plan6Needed = PhysicalChannelInformationPlanNeeded(valuesForWriting.PhysicalChannelInformationPlan6.Value, device.PhysicalChannelInformationPlan6.Value);

            PreparePendingOperation(DeviceOperationType.CHP_S, planNeeded || plan2Needed || plan3Needed || plan4Needed || plan5Needed || plan6Needed);
            PreparePendingOperation(DeviceOperationType.MAP_S, true);

            PreparePendingOperation(DeviceOperationType.SAC_S, valuesForWriting.IPAddress.Value != device.IPAddress.Value
                                                                || valuesForWriting.Port.Value != device.Port.Value);

            PreparePendingOperation(DeviceOperationType.MRF_A, valuesForWriting.PM1NetworkStatus.Value != null && device.PM1NetworkStatus.Value != null && valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode)
                                                                    != device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode));
        }

        private bool PhysicalChannelInformationPlanNeeded(PhysicalChannelInformationPlan planForWriting, PhysicalChannelInformationPlan planInDevice)
        {
            return planForWriting != null && planInDevice != null && (planForWriting.GetChannelBaudRate(PhysicalChannels.Channel_1a) != planInDevice.GetChannelBaudRate(PhysicalChannels.Channel_1a)
                                                                 || planForWriting.GetChannelBaudRate(PhysicalChannels.Channel_1b) != planInDevice.GetChannelBaudRate(PhysicalChannels.Channel_1b)
                                                                 || planForWriting.GetChannelBaudRate(PhysicalChannels.Channel_2a) != planInDevice.GetChannelBaudRate(PhysicalChannels.Channel_2a)
                                                                 || planForWriting.GetChannelBaudRate(PhysicalChannels.Channel_2b) != planInDevice.GetChannelBaudRate(PhysicalChannels.Channel_2b)
                                                                 || planForWriting.GetChannelBaudRate(PhysicalChannels.Channel_3a) != planInDevice.GetChannelBaudRate(PhysicalChannels.Channel_3a)
                                                                 || planForWriting.GetChannelBaudRate(PhysicalChannels.Channel_3b) != planInDevice.GetChannelBaudRate(PhysicalChannels.Channel_3b));
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
