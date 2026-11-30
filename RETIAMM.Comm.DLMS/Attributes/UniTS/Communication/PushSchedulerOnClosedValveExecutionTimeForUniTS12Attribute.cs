using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute : PushSchedulerBaseExecutionTimeForUniTS12Attribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PUSH_SCHEDULER_FOR_CLOSED_VALVE };

        public PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute(IDevice device, MicroOperationParam microOpeParam, ModelParam[] modelParams)
           : base(new byte[] { 0, 1, 15, 0, 4, 255 }, 22, 4, device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnClosedValveExecutionTimeForUniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings1OnClosedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings2OnClosedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings3OnClosedValve;
        }

        public override IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting)
        {
            return values.PushSchedulerSettings4OnClosedValve;
        }
    }
}
