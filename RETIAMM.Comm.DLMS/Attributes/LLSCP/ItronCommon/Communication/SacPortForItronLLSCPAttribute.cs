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
    public class SacPortForItronLLSCPAttribute : DLMSNumericAttribute<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.SAC_IP;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_PORT };

        public SacPortForItronLLSCPAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 8, 128, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SacPortForItronLLSCPAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple(Value); } }

        protected override void OnAcquireValue(object value)
        {
            Value = (ushort) value;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort port = Convert.ToUInt16(valuesForWriting.Port.Value);
            SetValue(port, valuesForWriting.Port.ValueException);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            string port = Value.ToString();
            valuesForReading.Port.SetValue(port, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Port.SetValue(valuesForWriting.Port.Value, valuesForWriting.Port.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Port.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return Value.ToString();
        }       
    }
}
