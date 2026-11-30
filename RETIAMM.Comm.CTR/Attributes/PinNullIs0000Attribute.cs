using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class PinNullIs0000Attribute : PinAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PIN_NULL_IS_0000 };

        private const string NullPin = "0000";

        public PinNullIs0000Attribute(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinNullIs0000Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            string val = valuesForWriting.SimPin.Value;
            if (val.IsNullOrEmpty())
                val = NullPin;

            SetValue(val);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (!Value.IsNullOrEmpty() && Value == NullPin)
                Value = "";

            valuesForReading.SimPin.SetValue(Value, ValueException);
        }
    }
}