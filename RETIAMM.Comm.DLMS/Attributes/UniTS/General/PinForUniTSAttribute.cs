using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using System.Globalization;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PinForUniTSAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PIN;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PIN };

        public PinForUniTSAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PinForUniTSAttribute(IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : this(new byte[] { 0, 0, 25, 4, 0, 255 }, 45, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PinForUniTSAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
           : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PinForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort? pin = valuesForWriting.SimPin.Value.TryParseAsUshort(CultureInfo.InvariantCulture);
            SetValue(pin != null && pin.Value > 0 ? pin.Value : (ushort)0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.SetValue(Value.FormatAsUIPin(), ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SimPin.SetValue(valuesForWriting.SimPin.Value, valuesForWriting.SimPin.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SimPin.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.SimPin.Value, false);
        }
    }
}