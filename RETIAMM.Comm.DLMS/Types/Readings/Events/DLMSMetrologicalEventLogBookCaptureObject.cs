using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public class DLMSMetrologicalEventLogBookCaptureObject : MetrologicalEventLogBookCaptureObjects
    {
        public DLMSMetrologicalEventLogBookCaptureObject(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixSeconds = (uint)RawValues[0];
            UnixTime = UnixSeconds.UnixSecondsToUtcTime();

            EventCode = (byte)RawValues[1];
            EventCounter = (ushort)RawValues[2];
        }
    }
}