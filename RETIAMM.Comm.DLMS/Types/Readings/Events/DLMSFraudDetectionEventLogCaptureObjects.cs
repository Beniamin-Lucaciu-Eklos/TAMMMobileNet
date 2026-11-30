using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public abstract class DLMSFraudDetectionEventLogCaptureObjects : DLMSEventLogCaptureObjectsBase
    {
        public DLMSFraudDetectionEventLogCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }
    }
}
