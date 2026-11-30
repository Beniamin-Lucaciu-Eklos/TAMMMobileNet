using System;

namespace RETIAMM.Contracts.Devices
{
    public class PushSchedulerExecutionTime : IEquatable<PushSchedulerExecutionTime>
    {
        public uint? Year { get; set; }

        public uint? Month { get; set; }

        public uint? DayOfMonth { get; set; }

        public uint? DayOfWeek { get; set; }

        public TimeSpan? AwakeningTime { get; set; }

        public bool IsValid()
        {
            return Year != null
                && Month != null
                && DayOfMonth != null
                && DayOfWeek != null
                && AwakeningTime != null;
        }

        public static bool operator ==(PushSchedulerExecutionTime a, PushSchedulerExecutionTime b)
        {
            if (System.Object.ReferenceEquals(a, b))
                return true;

            if (((object)a == null) || ((object)b == null))
            {
                return false;
            }

            return a.Equals(b);
        }

        public static bool operator !=(PushSchedulerExecutionTime a, PushSchedulerExecutionTime b)
        {
            return !(a == b);
        }

        public override bool Equals(object obj)
        {
            if (obj == null)
                return false;

            PushSchedulerExecutionTime psh = obj as PushSchedulerExecutionTime;
            if ((object)psh == null)
                return false;

            return Equals(psh);
        }

        public bool Equals(PushSchedulerExecutionTime other)
        {
            if ((object)other == null)
                return false;

            return Year == other.Year
                    && Month == other.Month
                    && DayOfMonth == other.DayOfMonth
                    && DayOfWeek == other.DayOfWeek
                    && AwakeningTime == other.AwakeningTime;
        }

        public override int GetHashCode()
        {
            int hashCode = Year.GetHashCode()
                            ^ Month.GetHashCode()
                            ^ DayOfMonth.GetHashCode()
                            ^ DayOfWeek.GetHashCode()
                            ^ AwakeningTime.GetHashCode();

            return hashCode;
        }
    }
}
