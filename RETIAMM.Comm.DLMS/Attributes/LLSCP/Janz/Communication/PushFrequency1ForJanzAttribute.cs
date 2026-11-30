using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public class PushFrequency1ForJanzAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PUSH_FREQUENCY1 };

        public PushFrequency1ForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 128, 30, 50, 255 }, 3, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushFrequency1ForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PushFrequency1.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PushFrequency1.Invalidate(exInvalidate);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PushFrequency1.Value.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PushFrequency1.SetValue(valuesForWriting.PushFrequency1.Value, valuesForWriting.PushFrequency1.ValueException);
        }
    }
}