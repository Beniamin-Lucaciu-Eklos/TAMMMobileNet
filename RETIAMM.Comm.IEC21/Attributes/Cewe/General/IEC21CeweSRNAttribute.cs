using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.IEC21.Attributes.Cewe.General
{
    public class IEC21CeweSRNAttribute : IEC21StringAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SN };

        public IEC21CeweSRNAttribute(IDevice device)
            : base(0x108700, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweSRNAttribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }
    }
}