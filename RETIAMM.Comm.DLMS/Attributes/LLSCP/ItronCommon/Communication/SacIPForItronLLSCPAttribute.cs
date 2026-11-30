using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Helpers;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronCommon.Communication
{
    public class SacIPForItronLLSCPAttribute : DLMSStringAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.SAC_IP;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_IP };

        public SacIPForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 7, 128, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SacIPForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return Value != null
                    ? TSM.DLMS.TypedValue.CreateSimple(Value.ToUintIPAddress())
                    : TSM.DLMS.TypedValue.CreateNull();
            }
        }

        protected override void OnAcquireValue(object value)
        {
            Value = ((uint)value).ToIPAddress();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return Value != null ? Value : null;
        }
    }
}
