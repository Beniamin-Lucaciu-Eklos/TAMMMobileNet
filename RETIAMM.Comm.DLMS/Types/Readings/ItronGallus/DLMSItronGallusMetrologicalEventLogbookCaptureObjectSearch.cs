using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus
{
    public class DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch : CaptureObjectsSearch<ushort, DLMSItronGallusMetrologicalEventLogBookCaptureObject>
    {
        protected override DLMSItronGallusMetrologicalEventLogBookCaptureObject ParseResult(object[] result)
        {
            return new DLMSItronGallusMetrologicalEventLogBookCaptureObject(result);
        }

        public override bool HasResults { get { return this.Results.Count > 0; } }
    }
}
