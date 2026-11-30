using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsEndAttribute : ClockDaylightSavingsAttribute
    {
        public ClockDaylightSavingsEndAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeZoneInfo tzi = valuesForWriting.TimeZone.Value.ToTimeZoneInfo();
            byte[] byEnd;

            if (tzi.Id == KnownTimeZoneId.WEuropeStandardTimeId || tzi.Id == KnownTimeZoneId.FLEStandardTimeId)
            {
                byEnd = new byte[] { 0xFF, 0xFF, 0x0A, 0xFE, 0x07, 0x03, 0x00, 0x00, 0x00, 0x00, 0x3C, 0x00 };
            }
            else if (tzi.Id == KnownTimeZoneId.GMTStandardTimeId)
            {
                byEnd = new byte[] { 0xFF, 0xFF, 0x0A, 0xFE, 0x07, 0x02, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00 };
            }
            else
            {
                byEnd = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
            }

            SetValue(byEnd);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(Value, false);
        }
    }
}
