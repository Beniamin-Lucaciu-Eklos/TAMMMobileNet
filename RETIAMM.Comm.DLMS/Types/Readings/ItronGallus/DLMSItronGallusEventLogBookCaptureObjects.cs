using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus
{
    public class DLMSItronGallusEventLogBookCaptureObjects : EventLogBookCaptureObjects
    {
        public DLMSItronGallusEventLogBookCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            EventCounter = (ushort)RawValues[1];
            EventCode = (byte)RawValues[2];
        }
    }
}