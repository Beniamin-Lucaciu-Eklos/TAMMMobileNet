using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus
{
    public class DLMSItronGallusDailyLoadProfileCaptureObjectsSearch : CaptureObjectsSearch<uint, DLMSItronGallusDailyLoadProfileCaptureObjects>
    {
        protected override DLMSItronGallusDailyLoadProfileCaptureObjects ParseResult(object[] result)
        {
            return new DLMSItronGallusDailyLoadProfileCaptureObjects(result);
        }

        public override bool HasResults { get { return this.Results.Count > 0; } }
    }
}
