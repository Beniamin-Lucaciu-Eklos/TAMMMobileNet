using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Communication
{
    public class ModemRadioStatusForJanzAttribute : DLMSAttribute<byte>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MODEM_STATUS };

        private const byte On = 1;
        private const byte Off = 0;

        public ModemRadioStatusForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 128, 30, 11, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ModemRadioStatusForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple(Value); } }

        protected override void OnAcquireValue(object value)
        {
            Value = (byte)value;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ModemStatus status = Value == Off 
                ? ModemStatus.Off 
                : ModemStatus.On;
            valuesForReading.ModemStatus.SetValue(status, ValueException);

        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
           SetValue(valuesForWriting.ModemStatus.Value == ModemStatus.On ? On : Off);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.ModemStatus.SetValue(valuesForWriting.ModemStatus.Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.ModemStatus.Invalidate(exInvalidate);
        }
        
        public override byte Value { get; protected set; }
    }
}