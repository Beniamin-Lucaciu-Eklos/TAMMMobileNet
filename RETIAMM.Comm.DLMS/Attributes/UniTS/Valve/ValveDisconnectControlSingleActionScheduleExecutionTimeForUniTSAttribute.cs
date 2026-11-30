using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Valve;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute : ValveDisconnectControlSingleActionScheduleExecutionTimeBaseAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_MANAGEMENT_SCRIPT_EXECUTION_TIME };

        public ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveDisconnectControlSingleActionScheduleExecutionTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override byte[] DefaultDate
        {
            get
            {
                return new byte[] { 0x07, 0xE6, 0x1, 0x1, 0xFF }; //2022-01-01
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

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.ValveOutputState.Value)
            {
                valuesForReading.ValveControlState.SetValue(ValveControlStateValues.ReadyForReconnection);
            }
            else
            {
                valuesForReading.ValveOutputState.SetValue(false);
                valuesForReading.ValveControlState.SetValue(ValveControlStateValues.Disconnected);
            }

        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            // nothing to do here
        }

        public override DateTime Value { get; protected set; }
    }
}
