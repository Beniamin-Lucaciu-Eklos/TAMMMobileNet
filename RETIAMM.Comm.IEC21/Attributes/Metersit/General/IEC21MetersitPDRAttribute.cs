using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitPDRAttribute : IEC21StringAttribute
    {
        public const string DefaultValue = "00000000000000";
        public const int MaxLength = 14;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PDR };

        public IEC21MetersitPDRAttribute(IDevice device)
            : base(3001, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPDRAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            base.OnAcquireValue(value);

            if(!Value.IsNullOrWhiteSpace())
                Value = Value.PadLeft(MaxLength, '0');
            else
                Value = DefaultValue;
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
            SetValue(valuesForWriting.MeteringPointID.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MeteringPointID.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MeteringPointID.SetValue(valuesForWriting.MeteringPointID.Value, valuesForWriting.MeteringPointID.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MeteringPointID.Invalidate(exInvalidate);
        }
    }
}
