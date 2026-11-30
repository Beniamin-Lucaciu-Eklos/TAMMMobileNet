using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.Readings.Enrolling
{
    public class DLMSEnrollingDetectedListCaptureObjectsSearch<TCapture> : CaptureObjectsSearch<uint, TCapture> where TCapture : EnrollingCaptureObjects, new()
    {
        protected override TCapture ParseResult(object[] result)
        {
            TCapture captureObjects = new TCapture();
            captureObjects.RawValues = result;
            return captureObjects;
        }

        public override bool HasResults { get { return this.Results.Count > 0; } }
    }
}
