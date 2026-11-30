using RETIAMM.Comm.Dlms.Attributes.UniTS.Valve;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSiconia.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute : ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute
    {
        protected new static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected new static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME_SICONIA };

        public ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public new static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSSiconiaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override byte[] DefaultDate
        {
            get
            {
                return new byte[] { 0x07, (byte)0xE6, 0x1, 0x1, 0x4 }; //2022-01-01
            }
        }

        protected override byte[] DefaultTime
        {
            get
            {
                return new byte[] { 0, 0, 0, 1 };//00:01
            }
        }

        protected override int DefaultYear
        {
            get
            {

                return 2022;
            }
        }
    }
}
