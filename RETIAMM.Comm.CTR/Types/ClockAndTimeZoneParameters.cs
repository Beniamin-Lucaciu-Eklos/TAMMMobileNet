using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Types
{
    public class ClockAndTimeZoneParameters
    {
        public DateTime Clock { get; set; }
        public KnownTimeZoneValues? TimeZone { get; set; }
    }
}
