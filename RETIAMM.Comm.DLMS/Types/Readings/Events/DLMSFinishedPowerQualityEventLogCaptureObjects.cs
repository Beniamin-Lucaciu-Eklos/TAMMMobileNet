using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public abstract class DLMSFinishedPowerQualityEventLogCaptureObjects : DLMSEventLogCaptureObjectsBase
    {
        public DateTime? StartTimestamp { get; protected set; }

        public DLMSFinishedPowerQualityEventLogCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }
    }
}
