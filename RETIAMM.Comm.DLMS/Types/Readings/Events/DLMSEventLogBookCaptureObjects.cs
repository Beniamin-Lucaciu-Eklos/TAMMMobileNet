using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public class DLMSEventLogBookCaptureObjects : EventLogBookCaptureObjects
    {
        public DLMSEventLogBookCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixSeconds = (uint)RawValues[0];
            UnixTime = UnixSeconds.UnixSecondsToUtcTime();

            EventCounter = (ushort)RawValues[1];
            EventCode = (byte)RawValues[2];
        }
    }
}