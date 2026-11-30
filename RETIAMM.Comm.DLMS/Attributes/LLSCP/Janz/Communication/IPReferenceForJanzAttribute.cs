using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Communication
{
    public class IPReferenceForJanzAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.INTERNAL_PORT };

        public IPReferenceForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 1, 0, 255 }, 42, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IPReferenceForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.InternalIPAddress.Value.ToUintIPAddress());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InternalIPAddress.SetValue(Value.ToIPAddress(), this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.InternalIPAddress.SetValue(valuesForWriting.InternalIPAddress.Value, valuesForWriting.InternalIPAddress.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InternalIPAddress.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.InternalIPAddress.Value;
        }
    }
}
