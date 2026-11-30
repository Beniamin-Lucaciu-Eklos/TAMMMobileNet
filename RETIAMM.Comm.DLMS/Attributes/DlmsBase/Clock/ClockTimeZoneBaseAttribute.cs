using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockTimeZoneBaseAttribute : DLMSShortAttribute
    {
        public ClockTimeZoneBaseAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public void SetValue(TimeSpan value)
        {
            base.SetValue((short)value.TotalMinutes);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeSpan tsOffset = valuesForWriting.TimeZone.Value.ToTimeZoneInfo().BaseUtcOffset;
            SetValue(tsOffset);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            short tzMinutes = Value;
            KnownTimeZoneValues? knownTimeZone = tzMinutes.ToKnownTimeZone();
            valuesForReading.TimeZone.SetValue(knownTimeZone, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.TimeZone.SetValue(valuesForWriting.TimeZone.Value, valuesForWriting.TimeZone.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TimeZone.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            KnownTimeZoneValues? knownTimeZone = this.Value.ToKnownTimeZone();
            return DLMSDescriptionsHelper.GetValueAsString(knownTimeZone != null
                                                            ? DBEnum<KnownTimeZoneValues>.GetDBValue(knownTimeZone.Value)
                                                            : string.Empty, false);
        }
    }
}