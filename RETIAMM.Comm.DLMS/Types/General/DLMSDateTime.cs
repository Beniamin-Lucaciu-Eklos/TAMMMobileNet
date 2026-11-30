using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using TSM;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public enum DLMSDateTimeProtocolMode
    {
        AsDateTimeFormat,
        AsOctetString,
        AsSecondsInUShort
    }

    public enum DLMSDateTimeFormat
    {
        DateTime,
        Time
    }

    [Flags]
    public enum DLMSDateTimeMissing
    {
        None = 0x0,
        Year = 0x1,
        Month = 0x2,
        Day = 0x4,
        DayOfWeek = 0x8,
        Hour = 0x10,
        Minute = 0x20,
        Second = 0x40,
        Hundredths = 0x80,
        Deviation = 0x100
    }

    public class DLMSDateTime : IConvertible
    {
        public const byte MandatoryHundredths = 0x0;
        public const ushort LastJudgmentYear = 2184;
        public const byte LastJudgmentValueForDmhMs = 0x08;

        public const ushort NotSpecifiedYear = 0xFFFF;
        public const byte NotSpecifiedMonth = 0xFF;
        public const byte NotSpecifiedDay = 0xFF;
        public const byte NotSpecifiedWeekDay = 0xFF;
        public const short NotSpecifiedDeviation = -32768;// 0x8000;
        public const byte NotSpecifiedHour = 0xFF;
        public const byte NotSpecifiedMinute = 0xFF;
        public const byte NotSpecifiedSecond = 0xFF;
        public const byte NotSpecifiedHundredths = 0xFF;

        public bool IsNotSpecifiedYear { get; private set; }
        public bool IsNotSpecifiedMonth { get; private set; }
        public bool IsNotSpecifiedDay { get; private set; }

        public static DateTime CreateDisabledForUniTSDateTime()
        {
            DateTime dtDisabledForUniTS = new DateTime(DLMSDateTime.NotSpecifiedYear, DLMSDateTime.NotSpecifiedMonth, DLMSDateTime.NotSpecifiedDay,
                                                    DLMSDateTime.NotSpecifiedHour, DLMSDateTime.NotSpecifiedMinute, DLMSDateTime.NotSpecifiedSecond, DLMSDateTime.NotSpecifiedHundredths, DateTimeKind.Utc);
            return dtDisabledForUniTS;
        }

        public static DateTime CreateLastJudgmentDateTime()
        {
            DateTime dtLastJudgment = new DateTime(DLMSDateTime.LastJudgmentYear, DLMSDateTime.LastJudgmentValueForDmhMs, DLMSDateTime.LastJudgmentValueForDmhMs,
                                                    DLMSDateTime.LastJudgmentValueForDmhMs, DLMSDateTime.LastJudgmentValueForDmhMs, DLMSDateTime.LastJudgmentValueForDmhMs, DLMSDateTime.MandatoryHundredths, DateTimeKind.Utc);
            return dtLastJudgment;
        }

        public DLMSDateTime(TimeSpan value, DLMSDateTimeFormat format)
            : this(DateTime.Now.Date.Add(value), format, DLMSDateTimeMissing.None, TSM.DLMS.ClockStatus.NotSpecified)
        {
        }

        public DLMSDateTime(TimeSpan value, DLMSDateTimeFormat format, DLMSDateTimeMissing missing, TSM.DLMS.ClockStatus clockStatus)
            : this(DateTime.Now.Date.Add(value), format, missing, clockStatus)
        {
        }

        public DLMSDateTime(DateTime value, DLMSDateTimeFormat format)
            : this(value, format, DLMSDateTimeMissing.None, TSM.DLMS.ClockStatus.NotSpecified)
        {
        }

        public DLMSDateTime(DateTime value, DLMSDateTimeFormat format, DLMSDateTimeMissing missing, TSM.DLMS.ClockStatus clockStatus)
        {
            Value = value;
            Format = format;
            Missing = missing;
            ClockStatus = clockStatus;
        }

        public DLMSDateTime(byte[] data)
        {
            if (data.Length == 12)
            {
                InitializeByDateTimeOctetString(data);
            }
            else if (data.Length == 4)
            {
                InitializeByTimeOctetString(data);
            }
            else
                throw new ArgumentException("Wrong data byte length");
        }

        public DLMSDateTime(int? year, int? month, int? day, int? hour, int? minute, int? second, int? hundredths,
                            bool isDeviationSpecified, DLMS.ClockStatus clockStatus)
        {
            Initialize(year, month, day, hour, minute, second, hundredths, isDeviationSpecified, clockStatus);
        }

        private void InitializeByDateTimeOctetString(byte[] data)
        {
            Format = DLMSDateTimeFormat.DateTime;
            Missing = DLMSDateTimeMissing.None;

            int pos = 0;

            int year = data.GetUInt16(pos);
            IsNotSpecifiedYear = year == NotSpecifiedYear;
            if (year == NotSpecifiedYear || year == 0)
            {
                year = DateTime.MinValue.Year;
                Missing |= DLMSDateTimeMissing.Year;
            }

            pos += 2;
            int month = data[pos++];
            IsNotSpecifiedMonth = month == NotSpecifiedMonth;
            if (month == 0 || month == NotSpecifiedMonth || month == 0xFE || month == 0xFD)
            {
                month = 1;
                Missing |= DLMSDateTimeMissing.Month;
            }

            int day = data[pos++];
            IsNotSpecifiedDay = day == NotSpecifiedDay;
            if (day < 1 || day == NotSpecifiedDay)
            {
                day = 1;
                Missing |= DLMSDateTimeMissing.Day;
            }
            else if (day == 0xFD || day == 0xFE)
            {
                day = DateTime.DaysInMonth(year, month) + (sbyte)day + 2;
            }

            //Skip week day
            ++pos;

            int hours = data[pos++];
            if (hours == NotSpecifiedHour)
            {
                hours = 0;
                Missing |= DLMSDateTimeMissing.Hour;
            }

            int minutes = data[pos++];
            if (minutes == NotSpecifiedMinute)
            {
                minutes = 0;
                Missing |= DLMSDateTimeMissing.Minute;
            }

            int seconds = data[pos++];
            if (seconds == NotSpecifiedSecond)
            {
                seconds = 0;
                Missing |= DLMSDateTimeMissing.Second;
            }

            int hundredths = data[pos++];
            if (hundredths != NotSpecifiedHundredths && hundredths != 0)
            {
                hundredths *= 10;
            }
            else
            {
                hundredths = 0;
                Missing |= DLMSDateTimeMissing.Hundredths;
            }

            int deviation = data.GetInt16(pos);
            pos += 2;

            ClockStatus = (TSM.DLMS.ClockStatus)data[pos++];

            if ((deviation & 0xFFFF) != NotSpecifiedDeviation && year != 1)
            {
                Value = DateTime.SpecifyKind(new DateTime(year, month, day, hours, minutes, seconds, hundredths), DateTimeKind.Utc);
                Value = Value.AddMinutes(deviation);
                Value = Value.ToLocalTime();
            }
            else
            {
                Value = new DateTime(year, month, day, hours, minutes, seconds, hundredths);
            }
        }

        private void InitializeByTimeOctetString(byte[] data)
        {
            Format = DLMSDateTimeFormat.Time;

            int pos = 0;
            int hours = data[pos++];
            int minutes = data[pos++];
            int seconds = data[pos++];
            int hundredths = data[pos++];

            Initialize(null, null, null, hours, minutes, seconds, hundredths, true, DLMS.ClockStatus.NotSpecified);
        }

        private void Initialize(int? year, int? month, int? day, int? hour, int? minute, int? second, int? hundredths,
                                bool isDeviationSpecified, DLMS.ClockStatus clockStatus)
        {
            Missing = DLMSDateTimeMissing.None;

            IsNotSpecifiedYear = year.HasValue && year.Value == NotSpecifiedYear;
            if (year == null || year < 1 || year == NotSpecifiedYear)
            {
                Missing |= DLMSDateTimeMissing.Year;
                year = DateTime.MinValue.Year;
            }

            DaylightSavingsBegin = month == 0xFE;
            DaylightSavingsEnd = month == 0xFD;

            IsNotSpecifiedMonth = month.HasValue && month.Value == NotSpecifiedMonth;
            if (month == null || month < 1 || month > 12)
            {
                Missing |= DLMSDateTimeMissing.Month;
                month = 1;
            }

            IsNotSpecifiedDay = day.HasValue && day.Value == NotSpecifiedDay;
            if (day == null || day < 1 || day > 31)
            {
                Missing |= DLMSDateTimeMissing.Day;
                day = 1;
            }

            if (hour == null || hour < 0 || hour > 24)
            {
                Missing |= DLMSDateTimeMissing.Hour;
                hour = 0;
            }

            if (minute == null || minute < 0 || minute > 60)
            {
                Missing |= DLMSDateTimeMissing.Minute;
                minute = 0;
            }

            if (second == null || second < 0 || second > 60)
            {
                Missing |= DLMSDateTimeMissing.Second;
                second = 0;
            }

            if (hundredths == null || hundredths < 0 || hundredths > 100)
            {
                Missing |= DLMSDateTimeMissing.Hundredths;
                hundredths = 0;
            }

            if (!isDeviationSpecified)
                Missing |= DLMSDateTimeMissing.Deviation;

            ClockStatus = clockStatus;

            Value = new DateTime(year.Value, month.Value, day.Value, hour.Value, minute.Value, second.Value, hundredths.Value * 10);
        }

        public byte[] GetBytes()
        {
            if (Format == DLMSDateTimeFormat.DateTime)
                return GetDateTimeBytes();
            else
                return GetTimeBytes();
        }

        private byte[] GetDateTimeBytes()
        {
            List<byte> data = new List<byte>();
            DateTime tm;

            if ((Missing & DLMSDateTimeMissing.Deviation) == 0)
            {
                tm = Value;
            }
            else
            {
                if (TimeZone.CurrentTimeZone.GetUtcOffset(Value).TotalMinutes == 0)
                {
                    tm = Value;
                }
                else
                {
                    tm = Value.ToUniversalTime();
                }
            }

            if ((Missing & DLMSDateTimeMissing.Year) == 0)
            {
                data.Append((ushort)tm.Year);
            }
            else
            {
                data.Append(NotSpecifiedYear);
            }

            if ((Missing & DLMSDateTimeMissing.Month) == 0)
            {
                if (DaylightSavingsBegin)
                {
                    data.Add(0xFE);
                }
                else if (DaylightSavingsEnd)
                {
                    data.Add(0xFD);
                }
                else
                {
                    data.Add((byte)tm.Month);
                }
            }
            else
            {
                data.Add(NotSpecifiedMonth);
            }

            if ((Missing & DLMSDateTimeMissing.Day) == 0)
            {
                data.Add((byte)tm.Day);
            }
            else
            {
                data.Add(NotSpecifiedDay);
            }

            data.Add(NotSpecifiedWeekDay);

            data.AddRange(GetTimeBytes());

            if ((Missing & DLMSDateTimeMissing.Deviation) == 0)
            {
                short deviation = (short)TimeZone.CurrentTimeZone.GetUtcOffset(Value).TotalMinutes;
                data.Append(deviation);
            }
            else
            {
                data.Append(NotSpecifiedDeviation);
            }

            data.Add((byte)ClockStatus);
            return data.ToArray();
        }

        private byte[] GetTimeBytes()
        {
            List<byte> data = new List<byte>();
            DateTime tm = Value;

            if ((Missing & DLMSDateTimeMissing.Hour) == 0)
            {
                data.Add((byte)tm.Hour);
            }
            else
            {
                data.Add(NotSpecifiedHour);
            }

            if ((Missing & DLMSDateTimeMissing.Minute) == 0)
            {
                data.Add((byte)tm.Minute);
            }
            else
            {
                data.Add(NotSpecifiedMinute);
            }

            if ((Missing & DLMSDateTimeMissing.Second) == 0)
            {
                data.Add((byte)tm.Second);
            }
            else
            {
                data.Add(NotSpecifiedSecond);
            }

            if ((Missing & DLMSDateTimeMissing.Hundredths) == 0)
            {
                data.Add((byte)(tm.Millisecond / 10));
            }
            else
            {
                data.Add(NotSpecifiedHundredths);
            }

            return data.ToArray();
        }

        public DateTime Value { get; private set; }

        public int Hundreths { get { return Value.Millisecond / 10; } }

        public DLMSDateTimeFormat Format { get; private set; }

        public DLMSDateTimeMissing Missing { get; private set; }

        public bool DaylightSavingsBegin { get; private set; }

        public bool DaylightSavingsEnd { get; private set; }

        public TSM.DLMS.ClockStatus ClockStatus { get; private set; }

        public override string ToString()
        {
            if (Missing != DLMSDateTimeMissing.None)
            {
                CultureInfo culture = CultureInfo.CurrentUICulture;
                List<string> shortDatePattern = new List<string>(culture.DateTimeFormat.ShortDatePattern.Split(new string[] { culture.DateTimeFormat.DateSeparator }, StringSplitOptions.RemoveEmptyEntries));
                List<string> shortTimePattern = new List<string>(culture.DateTimeFormat.LongTimePattern.Split(new string[] { culture.DateTimeFormat.TimeSeparator }, StringSplitOptions.RemoveEmptyEntries));

                if ((Missing & DLMSDateTimeMissing.Year) != 0)
                {
                    shortDatePattern.Remove("yyyy");
                }

                if ((Missing & DLMSDateTimeMissing.Month) != 0)
                {
                    shortDatePattern.Remove("M");
                    shortDatePattern.Remove("MM");
                }

                if ((Missing & DLMSDateTimeMissing.Day) != 0)
                {
                    shortDatePattern.Remove("d");
                    shortDatePattern.Remove("dd");
                }

                if ((Missing & DLMSDateTimeMissing.Hour) != 0)
                {
                    shortTimePattern.Remove("H");
                    shortTimePattern.Remove("HH");
                }

                if ((Missing & DLMSDateTimeMissing.Minute) != 0)
                {
                    shortTimePattern.Remove("m");
                    shortTimePattern.Remove("mm");
                }

                if ((Missing & DLMSDateTimeMissing.Second) != 0 || (shortTimePattern.Count == 1 && Value.Second == 0))
                {
                    shortTimePattern.Remove("s");
                    shortTimePattern.Remove("ss");
                }

                string format = null;

                if (shortDatePattern.Count != 0)
                {
                    format = string.Join(culture.DateTimeFormat.DateSeparator, shortDatePattern.ToArray());
                }

                if (shortTimePattern.Count != 0)
                {
                    if (format != null)
                        format += " ";
                    format += string.Join(culture.DateTimeFormat.TimeSeparator, shortTimePattern.ToArray());
                }

                if (format == null)
                {
                    return GetDateTimeBytes().ValueToString(true);
                }

                return Value.ToString(format);
            }

            return Value.ToString();
        }

        TypeCode IConvertible.GetTypeCode()
        {
            return TypeCode.String;
        }

        DateTime IConvertible.ToDateTime(IFormatProvider provider)
        {
            return Value;
        }

        string IConvertible.ToString(IFormatProvider provider)
        {
            return ToString();
        }

        bool IConvertible.ToBoolean(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        byte IConvertible.ToByte(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        char IConvertible.ToChar(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        decimal IConvertible.ToDecimal(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        double IConvertible.ToDouble(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        short IConvertible.ToInt16(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        int IConvertible.ToInt32(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        long IConvertible.ToInt64(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        sbyte IConvertible.ToSByte(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        float IConvertible.ToSingle(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        object IConvertible.ToType(Type conversionType, IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        ushort IConvertible.ToUInt16(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        uint IConvertible.ToUInt32(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        ulong IConvertible.ToUInt64(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }
    }
}