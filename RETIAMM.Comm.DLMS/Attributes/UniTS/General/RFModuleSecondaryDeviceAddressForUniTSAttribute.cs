using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;
using System.Globalization;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class RFModuleSecondaryDeviceAddressForUniTSAttribute : DLMSAttribute<DLMSRFDeviceAddress>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.DISCO_DLMS;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.DISCO };

        public RFModuleSecondaryDeviceAddressForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 31, 0, 0, 255 }, 73, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(RFModuleSecondaryDeviceAddressForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return ((byte[])this.Value).ToOctetString(); } }

        protected override void OnAcquireValue(object value)
        {
            Value = new DLMSRFDeviceAddress((byte[])value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort? disco = valuesForWriting.Disco.Value.TryParseAsUshort(CultureInfo.InvariantCulture);
            SetValue(new DLMSRFDeviceAddress(disco != null && disco.Value > 0 ? disco.Value : (ushort)0));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Disco.SetValue(this.Value.With(x => x.UtilityCode.FormatAsDlmsDisco()), this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Disco.SetValue(valuesForWriting.Disco.Value, valuesForWriting.Disco.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Disco.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.Disco.Value;
        }

        public override DLMSRFDeviceAddress Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException == null && this.Value != null; } }
    }
}