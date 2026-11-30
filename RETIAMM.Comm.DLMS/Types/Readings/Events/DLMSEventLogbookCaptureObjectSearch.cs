using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public class DLMSEventLogbookCaptureObjectSearch : CaptureObjectsSearch<ushort, DLMSEventLogBookCaptureObjects>
    {
        protected override DLMSEventLogBookCaptureObjects ParseResult(object[] result)
        {
            return new DLMSEventLogBookCaptureObjects(result);
        }

        public override bool HasResults { get { return this.Results.Count > 0; } }
    }
}
