using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.DailyLoadProfile
{
    public class DLMSDailyLoadProfileCaptureObjectsSearch : CaptureObjectsSearch<uint, DLMSDailyLoadProfileCaptureObjects>
    {
        protected override DLMSDailyLoadProfileCaptureObjects ParseResult(object[] result)
        {
            return new DLMSDailyLoadProfileCaptureObjects(result);
        }

        public override bool HasResults { get { return this.Results.Count > 0; } }
    }
}
