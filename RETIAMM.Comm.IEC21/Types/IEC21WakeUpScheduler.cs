using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.IEC21.Types
{
    public class IEC21WakeUpScheduler
    {
        public IEC21WakeUpScheduler(DateTime dtWakeUp, int wakeUpInterval)
        {
            WakeUp = dtWakeUp;
            WakeUpIntervalSeconds = wakeUpInterval;
        }

        public DateTime WakeUp { get; set; }

        public int WakeUpIntervalSeconds { get; set; }
    }
}
