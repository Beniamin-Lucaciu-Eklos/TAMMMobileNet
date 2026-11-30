using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PushSchedulerOnOpenedValveExecutionTimeForUniTS12Attribute : PushSchedulerBaseExecutionTimeForUniTS12Attribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PUSH_SCHEDULER_FOR_OPENED_VALVE };

        public PushSchedulerOnOpenedValveExecutionTimeForUniTS12Attribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PushSchedulerOnOpenedValveExecutionTimeForUniTS12Attribute(IDevice device, MicroOperationParam microOpeParam, ModelParam[] modelParams)
           : base(new byte[] { 0, 2, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnOpenedValveExecutionTimeForUniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings1OnOpenedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings2OnOpenedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings3OnOpenedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings4OnOpenedValve;
        }
    }
}
