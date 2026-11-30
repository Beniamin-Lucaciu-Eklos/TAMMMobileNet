using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute : PushSchedulerBaseExecutionTimeForUniTS12Attribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PUSH_SCHEDULER_FOR_BILLING_USING_OPENED_VALVE_SETTINGS };

        public PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute(IDevice device, MicroOperationParam microOpeParam, ModelParam[] modelParams)
            : base(new byte[] { 0, 3, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnBillingUsingValveOpenedSettingsExecutionTimeForUniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        private IDeviceValue<PushSchedulerExecutionTime> ComputeFromOpenedValveSettings(IDeviceValue<PushSchedulerExecutionTime> openedValveSettings)
        {
            IDeviceValue<PushSchedulerExecutionTime> bExT = new DeviceValue<PushSchedulerExecutionTime>(openedValveSettings.With(x => x.PropertyName));

            if (openedValveSettings.With(x => x.Value) != null)
            {
                PushSchedulerExecutionTime scheduler = new PushSchedulerExecutionTime();
                scheduler.Year = 0;
                scheduler.Month = 0;
                scheduler.DayOfMonth = 3;
                scheduler.DayOfWeek = 11;

                scheduler.AwakeningTime = openedValveSettings.Value.AwakeningTime;
                bExT.SetValue(scheduler);
            }

            return bExT;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedValveSettings(values.PushSchedulerSettings1OnOpenedValve) : values.PushSchedulerSettings1OnBillingState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedValveSettings(values.PushSchedulerSettings2OnOpenedValve) : values.PushSchedulerSettings2OnBillingState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedValveSettings(values.PushSchedulerSettings3OnOpenedValve) : values.PushSchedulerSettings3OnBillingState;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting)
        {
            return forWriting ? ComputeFromOpenedValveSettings(values.PushSchedulerSettings4OnOpenedValve) : values.PushSchedulerSettings4OnBillingState;
        }
    }
}
