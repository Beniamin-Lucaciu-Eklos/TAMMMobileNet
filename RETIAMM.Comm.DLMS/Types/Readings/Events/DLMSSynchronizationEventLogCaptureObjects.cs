using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public abstract class DLMSSynchronizationEventLogCaptureObjects : DLMSEventLogCaptureObjectsBase
    {
        public DateTime? FormerClock { get; protected set; }
        public DateTime? NewClock { get; protected set; }

        public DLMSSynchronizationEventLogCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }
    }
}
