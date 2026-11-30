using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Billing;

namespace RETIAMM.Comm.Dlms.Types.Readings.DailyLoadProfile
{
    public class DLMSDailyLoadProfileCaptureObjects : DailyLoadProfileCaptureObjects
    {
        public DLMSDailyLoadProfileCaptureObjects(object[] rawValues)
            : base(rawValues)
        {
        }

        protected override void OnAcquireRawValues()
        {
            UnixSeconds = (uint)RawValues[0];
            UnixTime = UnixSeconds.UnixSecondsToUtcTime();

            try
            {
                Diagnostics = (byte)RawValues[1];
            }
            catch
            {
                //Diagnostics is not mandatory datum
            }

            RawVB = (uint)RawValues[2];
            VB = RawVB * 0.001d;

            RawVE = (uint)RawValues[3];
            VE = RawVE * 0.001d;
        }
    }
}