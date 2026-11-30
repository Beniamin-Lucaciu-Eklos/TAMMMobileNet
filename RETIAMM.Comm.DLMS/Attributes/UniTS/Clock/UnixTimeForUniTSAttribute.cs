using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using TSM;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Clock
{
    public class UnixTimeForUniTSAttribute : DLMSAttribute<DateTime>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CLOCK_TIME_UNIX;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CLOCK };

        public const int MaxAllowedDeviationMinutes = 15;

        public UnixTimeForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 1, 1, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(UnixTimeForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                DateTime dtUtc;

                if (Value.Kind != DateTimeKind.Utc)
                    dtUtc = Value.ToUniversalTime();
                else
                    dtUtc = Value;

                uint seconds = dtUtc.ToUnixSeconds();

                return DLMS.TypedValue.CreateSimple(seconds);
            }
        }

        protected override void OnAcquireValue(object value)
        {
            uint seconds = (uint)value;
            Value = seconds.UnixSecondsToUtcTime();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalTime.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalTime.SetValue(valuesForWriting.LocalTime.Value, valuesForWriting.LocalTime.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalTime.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(values.LocalTime.Value);
        }

        public override DateTime Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != DateTime.MinValue; } }
    }
}
