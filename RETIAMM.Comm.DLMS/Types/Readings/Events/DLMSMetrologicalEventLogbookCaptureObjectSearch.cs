using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Events
{
    public class DLMSMetrologicalEventLogbookCaptureObjectSearch : CaptureObjectsSearch<ushort, DLMSMetrologicalEventLogBookCaptureObject>
    {
        protected override DLMSMetrologicalEventLogBookCaptureObject ParseResult(object[] result)
        {
            return new DLMSMetrologicalEventLogBookCaptureObject(result);
        }

        public override bool HasResults { get { return this.Results.Count > 0; } }
    }
}
