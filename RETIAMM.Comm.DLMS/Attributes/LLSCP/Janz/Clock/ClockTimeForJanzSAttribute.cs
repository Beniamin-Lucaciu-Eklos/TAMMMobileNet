using RETIAMM.Comm.Dlms.Attributes.UniTS.Clock;
using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Clock
{
    public class ClockTimeForJanzSAttribute : ClockTimeForUniTSAttribute
    {
        private TimeZoneInfo deviceTimezone;
        private DateTime toWriteDateTime;

        public ClockTimeForJanzSAttribute(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ClockTimeForJanzSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override DLMS.TypedValue TypedValue
        {
            get
            {
                return GetClockTypedValue();
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            base.SetValue(valuesForReading, valuesForWriting);

            toWriteDateTime = valuesForWriting.LocalTime.IsValid
                ? valuesForWriting.LocalTime.Value
                : DateTime.Now;
            deviceTimezone = (valuesForWriting.TimeZone.IsValid && valuesForWriting.TimeZone.Value.HasValue)
                ? valuesForWriting.TimeZone.Value.ToTimeZoneInfo()
                : valuesForReading.TimeZone.Value.ToTimeZoneInfo();
        }

        private TSM.DLMS.TypedValue GetClockTypedValue()
        {
            KnownTimeZoneValues? knowTimeZone = deviceTimezone.ToKnownTimeZone();
            bool isDaylight = knowTimeZone.HasValue
                ? knowTimeZone.Value.SupportsDLS() && deviceTimezone.IsDaylightSavingTime(toWriteDateTime)
                : false;
            TimeZoneInfo.AdjustmentRule ar = deviceTimezone.GetAdjustmentRuleFromDate(toWriteDateTime);
            double deviation = deviceTimezone.BaseUtcOffset.TotalMinutes;
            if (ar != null && isDaylight)
                deviation += ar.DaylightDelta.TotalMinutes;

            byte[] deviationBytes = deviation.ToTwoBigEndianBytes();

            return TSM.DLMS.TypedValue.CreateOctectString((byte)(Value.Year >> 8),
                                                                (byte)(Value.Year & 0xff),
                                                                (byte)Value.Month,
                                                                Value.DayOfMonth,
                                                                0xff,//DayOfWeek
                                                                Value.Hour,
                                                                Value.Minute,
                                                                Value.Second,
                                                                0xff,//Hundredths
                                                                deviationBytes[1],//Deviation
                                                                deviationBytes[0],//Deviation
                                                                0xFF);//Status
        }
    }
}