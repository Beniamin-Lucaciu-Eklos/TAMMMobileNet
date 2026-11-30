using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Extensions
{
    public static class DateTimeFormats
    {
        public static readonly string IT_DateTimeFormat = "dd/MM/yyyy HH.mm";
        public static readonly string ISO8601_DateTimeFormat = "yyyy-MM-dd HH:mm:ss";
        public static readonly string US_DateTimeFormat = "M/d/yyyy h:mm tt";
    }

    public static class DateTimeExtensions
    {
        public static void ToggleAssignTo(this TimeSpan? value, Action<TimeSpan?> assign)
        {
            TimeSpan tsForToggle = TimeSpan.MaxValue;
            assign(tsForToggle);
            assign(value);
        }
    }
}
