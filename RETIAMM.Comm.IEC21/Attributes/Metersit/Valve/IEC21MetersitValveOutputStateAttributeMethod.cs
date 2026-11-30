using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Valve
{
    public class IEC21MetersitValveOutputStateAttributeMethod : IEC21DeviceField<bool>
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_STATE };

        public IEC21MetersitValveOutputStateAttributeMethod(IDevice device)
            : base(5, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitValveOutputStateAttributeMethod), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            //nothing to do here
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                const string OpenedValue = "0";
                const string CloseValue = "1";
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value ? OpenedValue : CloseValue);
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.ValveOutputState.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ValveOutputState.SetValue(valuesForWriting.ValveOutputState.Value, valuesForWriting.ValveOutputState.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ValveOutputState.Invalidate(exInvalidate);
        }

        public override bool Value { get; protected set; }
    }
}