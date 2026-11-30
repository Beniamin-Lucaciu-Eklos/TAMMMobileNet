using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus
{
    public class DLMSItronGallusEventLogbookCaptureObjectSearch : CaptureObjectsSearch<ushort, DLMSItronGallusEventLogBookCaptureObjects>
    {
        protected override DLMSItronGallusEventLogBookCaptureObjects ParseResult(object[] result)
        {
            return new DLMSItronGallusEventLogBookCaptureObjects(result);
        }

        public override bool HasResults { get { return this.Results.Count > 0; } }
    }
}
