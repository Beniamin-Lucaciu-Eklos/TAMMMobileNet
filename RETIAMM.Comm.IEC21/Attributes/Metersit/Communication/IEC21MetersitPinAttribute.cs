using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitPinAttribute : IEC21StringAttribute
    {
        public IEC21MetersitPinAttribute(int register, IDevice device, params ModelParam[] modelParams) 
            : base(register, device, modelParams)
        {
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value);
                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.SimPin.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.Invalidate(exInvalidate);
        }
    }
}