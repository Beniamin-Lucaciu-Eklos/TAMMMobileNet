using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Billing;
using RETIAMM.Comm.Dlms.Helpers;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus
{
    public class DLMSItronGallusDailyLoadProfileCaptureObjects : DailyLoadProfileCaptureObjects
    {
        public DLMSItronGallusDailyLoadProfileCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixTime = DLMSHelper.GetTSMDateTimeForSafeDateTimeConversion((byte[])RawValues[0]).ToDateTime();
            UnixSeconds = UnixTime.ToUnixSeconds();

            RawVB = (uint)RawValues[2];
            VB = RawVB * 0.001d;

            RawVE = (uint)RawValues[3];
            VE = RawVE * 0.001d;
        }
    }
}