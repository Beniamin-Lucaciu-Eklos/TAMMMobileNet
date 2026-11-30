using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PM1RandomisationStartIntervalForUniTSAttribute : DLMSTimeAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_WAKE_UP_RANDOMISATION_START_INTERVAL };

        public PM1RandomisationStartIntervalForUniTSAttribute(IDevice device)
            : base(DLMSDateTimeProtocolMode.AsSecondsInUShort, new byte[] { 0, 1, 25, 9, 0, 255 }, 40, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1RandomisationStartIntervalForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeSpan tsRandomStart = valuesForWriting.PM1RandomAwakeningTime.Value != null ? valuesForWriting.PM1RandomAwakeningTime.Value.Value : TimeSpan.Zero;
            SetValue(tsRandomStart);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PM1RandomAwakeningTime.SetValue(this.IsValid ? this.Value : (TimeSpan?)null, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PM1RandomAwakeningTime.SetValue(valuesForWriting.PM1RandomAwakeningTime.Value, valuesForWriting.PM1RandomAwakeningTime.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PM1RandomAwakeningTime.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.PM1RandomAwakeningTime.Value);
        }
    }
}