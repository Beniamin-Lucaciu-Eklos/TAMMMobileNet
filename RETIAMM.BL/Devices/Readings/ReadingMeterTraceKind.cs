using DBEnum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices.Readings
{
    public enum ReadingMeterTraceKind
    {
        [DBValue("TPH")]
        TracePH,
        [DBValue("TTH")]
        TraceTH,
        [DBValue("TQmH")]
        TraceQmH,
        [DBValue("TQbH")]
        TraceQbH,
    }
}
