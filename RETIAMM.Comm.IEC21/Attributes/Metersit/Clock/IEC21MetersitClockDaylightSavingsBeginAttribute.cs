using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Clock
{
    public class IEC21MetersitClockDaylightSavingsBeginAttribute : IEC21MetersitClockDaylightSavingsAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.AUTO_DLS };

        public IEC21MetersitClockDaylightSavingsBeginAttribute(IDevice device)
            : base(20, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitClockDaylightSavingsBeginAttribute), SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            KnownTimeZoneValues? knownTimeZone;

            if (Enumerable.SequenceEqual(Value, ValueFromTimeZoneIdentifier(KnownTimeZoneId.GMTStandardTimeId)))
                knownTimeZone = KnownTimeZoneValues.GMTStandardTime;
            else
                knownTimeZone = KnownTimeZoneValues.WEuropeStandardTime;

            valuesForReading.TimeZone.SetValue(knownTimeZone, ValueException);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value);
                return tv;
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.TimeZone.SetValue(valuesForWriting.TimeZone.Value, valuesForWriting.TimeZone.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.TimeZone.Invalidate(exInvalidate);
        }

        protected override string ValueFromTimeZoneIdentifier(string timezoneIdentifier)
        {
            string strValue;

            if (timezoneIdentifier == KnownTimeZoneId.WEuropeStandardTimeId || timezoneIdentifier == KnownTimeZoneId.FLEStandardTimeId)
            {
                strValue = "4278449922";
            }
            else if (timezoneIdentifier == KnownTimeZoneId.GMTStandardTimeId)
            {
                strValue = "4278449921";
            }
            else
            {
                strValue = "4294967295";
            }

            return strValue;
        }
    }
}
