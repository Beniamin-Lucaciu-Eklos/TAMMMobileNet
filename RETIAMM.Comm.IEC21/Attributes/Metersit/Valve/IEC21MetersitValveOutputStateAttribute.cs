using RETIAMM.Comm.IEC21.Helpers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CommResources = RETIAMM.Resources.Comm.ResourcesHelper;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Valve
{
    public class IEC21MetersitValveOutputStateAttribute : IEC21DeviceField<bool>
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_STATE };

        public IEC21MetersitValveOutputStateAttribute(IDevice device)
            : base(4, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitValveOutputStateAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            const string OpenedValveValue = "2";
            const string ClosedValveValue = "1";

            string textValue = value[0];

            if ((textValue != OpenedValveValue) && (textValue != ClosedValveValue))
            {
                SetValue(false, new CriticalValueException("Unknown Valve Output State"));
            }
            else
            {
                bool isOpenValve = textValue == OpenedValveValue;
                SetValue(isOpenValve);
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.ValveOutputState.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveOutputState.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return CommResources.GetValveOutputStateDescription(values.ValveOutputState.Value);
        }

        public override bool Value { get; protected set; }
    }
}