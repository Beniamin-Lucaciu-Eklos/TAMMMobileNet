using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public abstract class IEC21MetersitUsernameAttribute : IEC21StringAttribute
    {
        public IEC21MetersitUsernameAttribute(int register, IDevice device, params ModelParam[] modelParams) 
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
            SetValue(valuesForWriting.Username.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Username.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Username.SetValue(valuesForWriting.Username.Value, valuesForWriting.Username.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Username.Invalidate(exInvalidate);
        }
    }
}