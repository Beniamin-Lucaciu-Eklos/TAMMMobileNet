using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using System.Globalization;
using RETIAMM.Comm.IEC21.Helpers;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Clock
{
    public class IEC21CeweClockAttribute : IEC21DeviceField<DateTime>
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CLOCK };

        public IEC21CeweClockAttribute(IDevice device)
            : base(0x100C00, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21CeweClockAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {

	        string rawDate = value[0].Replace("(","").Replace(")", "");
			//20170619,161555
	        DateTime dtValue;
			bool b = DateTime.TryParseExact(rawDate, "yyyyMMdd,HHmmss", CultureInfo.InvariantCulture,DateTimeStyles.None, out dtValue);
			
	        if (b)
	        {
				Value = dtValue;
			}
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                DateTime dtGenesis = Constants.GenesisDateTime;
                DateTime dtValue = Value;

                string secondsFromMidnight = string.Format(CultureInfo.InvariantCulture, "{0}", dtValue.ToTotalSecondsFromMidnight());
                string daysFrom2010 = string.Format(CultureInfo.InvariantCulture, "{0}", (dtValue.Date - dtGenesis.Date).TotalDays);

                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register + 1, daysFrom2010);
                tv.Add(Register, secondsFromMidnight);

                return tv;
            }
        }

        public override DateTime Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LocalTime.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LocalTime.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LocalTime.SetValue(valuesForWriting.LocalTime.Value, valuesForWriting.LocalTime.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LocalTime.Invalidate(exInvalidate);
        }
    }
}