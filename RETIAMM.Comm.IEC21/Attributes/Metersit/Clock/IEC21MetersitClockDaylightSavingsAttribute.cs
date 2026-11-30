using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.IEC21.Helpers;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Clock
{
    public abstract class IEC21MetersitClockDaylightSavingsAttribute : IEC21StringAttribute
    {
        public IEC21MetersitClockDaylightSavingsAttribute(int register, IDevice device, params ModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            TimeZoneInfo tzi = valuesForWriting.TimeZone.Value.ToTimeZoneInfo();
            string toSetValue = ValueFromTimeZoneIdentifier(tzi.Id);
            SetValue(toSetValue);
        }

        protected abstract string ValueFromTimeZoneIdentifier(string timezoneIdentifier);

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return IEC21DescriptionsHelper.GetValueAsString(true);
        }
    }
}
