using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices.Readings;
using System.Threading;
using System.Windows.Media;
using DBEnum;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;

namespace RETIAMM.BL.Devices.Readings
{
    public class ReadingMetrologicalEventLog : ReadingEventLog
    {
        public ReadingMetrologicalEventLog() : base()
        { }

        public ReadingMetrologicalEventLog(byte eventCode, DateTime unixTime)
            : base(eventCode, unixTime)
        {
        }
    }
}
