using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Valve
{
    public class ValveControlStateForUniTSAttribute : DLMSAttribute<ValveControlStateValues>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.VALVE_REMOTE_CONTROL;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_REMOTE_CONTROL };

        public ValveControlStateForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 3, 10, 255 }, 70, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveControlStateForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = (ValveControlStateValues)value;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.SetValue(Value);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveControlState.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetLocalizedDBDescription(values.ValveControlState.Value);
        }

        public override ValveControlStateValues Value { get; protected set; }
    }
}