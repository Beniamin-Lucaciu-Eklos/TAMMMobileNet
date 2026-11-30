using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.Valve
{
    public class ValveOutputStateForItronRF1sVGAttribute : DLMSBoolAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.VALVE_STATE;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_STATE };

        public ValveOutputStateForItronRF1sVGAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 3, 10, 255 }, 70, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ValveOutputStateForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveOutputState.SetValue(!Value);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveOutputState.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetValveOutputStateDescription(values.ValveOutputState.Value);
        }
    }
}