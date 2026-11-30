using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSWindowElement
    {
        public static DLMSWindowElement CreateDisabledForSamgasWithDigicomFw()
        {
            int wakeUpDurationMinutes = 1;

            DLMSDateTime startTime = new DLMSDateTime(DLMSDateTime.CreateLastJudgmentDateTime(), DLMSDateTimeFormat.DateTime);
            DLMSDateTime endTime = new DLMSDateTime(DLMSDateTime.CreateLastJudgmentDateTime().AddMinutes(wakeUpDurationMinutes), DLMSDateTimeFormat.DateTime);
            DLMSWindowElement windowElement = new DLMSWindowElement(startTime, endTime);

            return windowElement;
        }

        public static DLMSWindowElement CreateDisabledForUniTS()
        {
            TSM.DLMS.DateTime dtDisabled = new DLMS.DateTime(DLMSDateTime.NotSpecifiedYear,
                                                                 TSM.DLMS.Month.NotSpecified,
                                                                 DLMSDateTime.NotSpecifiedDay,
                                                                 TSM.DLMS.DayOfWeek.NotSpecified,
                                                                 DLMSDateTime.NotSpecifiedHour,
                                                                 DLMSDateTime.NotSpecifiedMinute,
                                                                 DLMSDateTime.NotSpecifiedSecond,
                                                                 DLMSDateTime.NotSpecifiedHundredths,
                                                                 DLMSDateTime.NotSpecifiedDeviation,
                                                                 DLMS.ClockStatus.NotSpecified);

            DLMSDateTime startTime = new DLMSDateTime(dtDisabled.ToByteArray());
            DLMSDateTime endTime = new DLMSDateTime(dtDisabled.ToByteArray());
            DLMSWindowElement windowElement = new DLMSWindowElement(startTime, endTime);
            return windowElement;
        }

        public static DLMSWindowElement CreateForEveryDay(TimeSpan tsAwakening, int wakeUpDurationMinutes)
        {
            DLMSDateTimeMissing defaultAwakeMissings = DLMSDateTimeMissing.Year | DLMSDateTimeMissing.Month | DLMSDateTimeMissing.Day | DLMSDateTimeMissing.DayOfWeek
                                            | DLMSDateTimeMissing.Deviation;
            DLMS.ClockStatus defaultAwakeClockStatus = DLMS.ClockStatus.NotSpecified;

            DLMSDateTime startTime = new DLMSDateTime(tsAwakening, DLMSDateTimeFormat.DateTime, defaultAwakeMissings, defaultAwakeClockStatus);
            DLMSDateTime endTime = new DLMSDateTime(tsAwakening.Add(new TimeSpan(0, wakeUpDurationMinutes, 0)), DLMSDateTimeFormat.DateTime, defaultAwakeMissings, defaultAwakeClockStatus);

            DLMSWindowElement windowElement = new DLMSWindowElement(startTime, endTime);

            return windowElement;
        }

        public DLMSWindowElement(DLMSDateTime startTime, DLMSDateTime endTime)
        {
            StartTime = startTime;
            EndTime = endTime;
        }

        public DLMSDateTime StartTime { get; private set; }
        public DLMSDateTime EndTime { get; private set; }

        public TimeSpan? AsTimeSpan
        {
            get
            {
                TimeSpan? firstValue = new TimeSpan(StartTime.Value.Hour, StartTime.Value.Minute, StartTime.Value.Second);
                return firstValue;
            }
        }

        public override string ToString()
        {
            return string.Format("Window - Start:{0}, End:{1}", StartTime, EndTime); ;
        }
    }

    public static class DLMSWindowElementExtensions
    {
        public static List<DLMSWindowElement> ToWindowElements(this IDeviceValues values)
        {
            List<DLMSWindowElement> windowElements = new List<DLMSWindowElement>();

            Action<TimeSpan?> addWindowElement = new Action<TimeSpan?>(ts =>
            {
                if (ts != null)
                {
                    int duration = values.WakeUpDurationMinutes.Value ?? values.Model.WakeUpDurationMinutesOrDefault;
                    windowElements.Add(DLMSWindowElement.CreateForEveryDay(ts.Value, duration));
                }
                else
                    windowElements.Add(DLMSWindowElement.CreateDisabledForUniTS());
            });

            IEnumerable<TimeSpan?> tsEntries = values.AwakeningTimes.Select(x => x.Value);
            addWindowElement(tsEntries.ElementAtOrDefault(0, null));
            addWindowElement(tsEntries.ElementAtOrDefault(1, null));
            addWindowElement(tsEntries.ElementAtOrDefault(2, null));
            addWindowElement(tsEntries.ElementAtOrDefault(3, null));

            return windowElements;
        }
    }
}
