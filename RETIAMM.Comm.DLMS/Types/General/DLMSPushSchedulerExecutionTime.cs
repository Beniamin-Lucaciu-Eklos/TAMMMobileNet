using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSPushSchedulerExecutionTime
    {
        protected static readonly byte[] DateUnspecified = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
        protected static readonly byte[] TimeUnspecified = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF };
        protected const byte NotSpecifiedValue = 0xFF;

        public DLMSPushSchedulerExecutionTime() { }

        public DLMSPushSchedulerExecutionTime(PushSchedulerExecutionTime et)
        {
            Initialize(et);
        }

        public void Initialize(PushSchedulerExecutionTime et)
        {
            if (et != null && et.IsValid())
            {
                Value = et;
                IsValid = true;
            }
        }

        public void Initialize(byte[] date, byte[] time)
        {
            Value = new PushSchedulerExecutionTime();

            BytesDate = date;
            BytesTime = time;

            TSM.DLMS.Date dDLMS = new TSM.DLMS.Date(date);
            TSM.DLMS.Time tDLMS = new TSM.DLMS.Time(time);

            Value.Year = 0;
            if (date[0] != NotSpecifiedValue && date[1] != NotSpecifiedValue)
                Value.Year = dDLMS.Year;

            switch ((byte)dDLMS.Month)
            {
                case NotSpecifiedValue:
                    Value.Month = 0;
                    break;

                case 0xFD:
                    Value.Month = 14;
                    break;

                case 0xFE:
                    Value.Month = 13;
                    break;

                default:
                    Value.Month = (uint)dDLMS.Month;
                    break;
            }

            switch (dDLMS.DayOfMonth)
            {
                case NotSpecifiedValue:
                    Value.DayOfMonth = 0;
                    break;

                case 0xFD:
                    Value.DayOfMonth = 32;
                    break;

                case 0xFE:
                    Value.DayOfMonth = 33;
                    break;

                default:
                    Value.DayOfMonth = dDLMS.DayOfMonth;
                    break;
            }

            switch ((byte)dDLMS.DayOfWeek)
            {
                case NotSpecifiedValue:
                    Value.DayOfWeek = 0;
                    break;

                case 0xD8:
                    Value.DayOfWeek = 8;
                    break;

                case 0xD7:
                    Value.DayOfWeek = 9;
                    break;

                case 0xD6:
                    Value.DayOfWeek = 10;
                    break;

                case 0xDC:
                    Value.DayOfWeek = 11;
                    break;

                case 0xDE:
                    Value.DayOfWeek = 12;
                    break;

                default:
                    Value.DayOfWeek = (uint)dDLMS.DayOfWeek;
                    break;
            }

            Value.AwakeningTime = new TimeSpan(tDLMS.Hour, tDLMS.Minute, 0);

            IsValid = true;
        }

        public DLMSPushSchedulerExecutionTime(byte[] date, byte[] time)
        {
            Initialize(date, time);
        }

        public TSM.DLMS.TypedValue GetTypedValue()
        {
            TSM.DLMS.TypedValue typedTime = GetTsmTime().ToByteArray().ToOctetString();
            TSM.DLMS.TypedValue typedDate = GetTsmDate().ToByteArray().ToOctetString();
            TSM.DLMS.TypedValue typedStructure = TSM.DLMS.TypedValue.CreateStruct(typedTime, typedDate);
            return typedStructure;
        }

        private TSM.DLMS.Time GetTsmTime()
        {
            if (Value != null && Value.AwakeningTime != null)
                return new TSM.DLMS.Time((byte)Value.AwakeningTime.Value.Hours, (byte)Value.AwakeningTime.Value.Minutes,0,0);
            return
                null;
        }

        private TSM.DLMS.Date GetTsmDate()
        {            
            TSM.DLMS.Date dt = new TSM.DLMS.Date(DateUnspecified);

            if(Value != null)
            {
                uint? year = Value.Year;
                uint? month = Value.Month;
                uint? dayOfMonth = Value.DayOfMonth;
                uint? dayOfWeek = Value.DayOfWeek;

                if (year != 0)
                    dt.Year = (ushort)year;

                if (month != 0)
                {
                    if (month == 14)
                        dt.Month = TSM.DLMS.Month.DaylightSavingsEnd;
                    else if (month == 13)
                        dt.Month = TSM.DLMS.Month.DaylightSavingsBegin;
                    else
                        dt.Month = (TSM.DLMS.Month)month;
                }

                if (dayOfMonth != 0)
                {
                    if (dayOfMonth == 32)
                        dt.DayOfMonth = 0xFD;
                    else if (dayOfMonth == 33)
                        dt.DayOfMonth = 0xFE;
                    else
                        dt.DayOfMonth = (byte)dayOfMonth;
                }

                if (dayOfWeek != 0)
                {
                    if (dayOfWeek == 8)
                        dt.DayOfWeek = (TSM.DLMS.DayOfWeek)0xD8;
                    else if (dayOfWeek == 9)
                        dt.DayOfWeek = (TSM.DLMS.DayOfWeek)0xD7;
                    else if (dayOfWeek == 10)
                        dt.DayOfWeek = (TSM.DLMS.DayOfWeek)0xD6;
                    else if (dayOfWeek == 11)
                        dt.DayOfWeek = (TSM.DLMS.DayOfWeek)0xDC;
                    else if (dayOfWeek == 12)
                        dt.DayOfWeek = (TSM.DLMS.DayOfWeek)0xDE;
                    else
                        dt.DayOfWeek = (TSM.DLMS.DayOfWeek)dayOfWeek;
                }
            }           

            return dt;
        }

        public PushSchedulerExecutionTime Value { get; protected set; }

        public byte[] BytesDate { get; protected set; }
        public byte[] BytesTime { get; protected set; }

        public bool IsValid { get; protected set; }

        public bool IsValidExecutionTime()
        {
            bool isValidForBaseCheck = Value != null && Value.IsValid() && BytesDate != null &&
                BytesTime != null;

            if (!isValidForBaseCheck)
                return false;

            int i = 0;
            bool atLeastOneDifference = false;
            foreach(byte b in BytesDate)
            {
                if (b != DateUnspecified[i])
                {
                    atLeastOneDifference = true;
                    break;
                }
                i += 1;
            }

            i = 0;
            if (!atLeastOneDifference)
            {
                foreach(byte b in BytesTime)
                {
                    if (b != TimeUnspecified[i])
                    {
                        atLeastOneDifference = true;
                        break;
                    }
                    i += 1;
                }
            }

            return atLeastOneDifference;
        }

        public override string ToString()
        {
            var dtBytes = BytesDate;
            if (dtBytes == null)
            {
                TSM.DLMS.Date tsmDate = GetTsmDate();
                dtBytes = tsmDate != null ? tsmDate.ToByteArray() : null;
            }
                

            var timeBytes = BytesTime;
            if (timeBytes == null)
            {
                TSM.DLMS.Time tsmTime = GetTsmTime();
                timeBytes = tsmTime != null ? tsmTime.ToByteArray() : null;
            }               

            return string.Format("DLMSPushSchedulerExecutionTime : Date:{0}, Time:{1}", dtBytes.ValueToString(), timeBytes.ValueToString());
        }
    }
}
