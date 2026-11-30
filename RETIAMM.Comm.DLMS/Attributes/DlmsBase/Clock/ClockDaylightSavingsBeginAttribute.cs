using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Clock
{
    public abstract class ClockDaylightSavingsBeginAttribute : ClockDaylightSavingsAttribute
    {
        public ClockDaylightSavingsBeginAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeZoneInfo tzi = valuesForWriting.TimeZone.Value.ToTimeZoneInfo();
            byte[] byBegin;

            if (tzi.Id == KnownTimeZoneId.WEuropeStandardTimeId || tzi.Id == KnownTimeZoneId.FLEStandardTimeId)
            {
                byBegin = new byte[] { 0xFF, 0xFF, 0x03, 0xFE, 0x07, 0x02, 0x00, 0x00, 0x00, 0x00, 0x78, 0x80 };
            }
            else if (tzi.Id == KnownTimeZoneId.GMTStandardTimeId)
            {
                byBegin = new byte[] { 0xFF, 0xFF, 0x03, 0xFE, 0x07, 0x01, 0x00, 0x00, 0x00, 0x00, 0x3C, 0x80 };
            }
            else
            {
                byBegin = new byte[] { 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF, 0xFF };
            }

            SetValue(byBegin);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return DLMSDescriptionsHelper.GetValueAsString(Value, false);
        }
    }
}