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
    public class IEC21MetersitClockAttribute : IEC21DeviceField<DateTime>
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CLOCK };

        public IEC21MetersitClockAttribute(IDevice device)
            : base(6, 2, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitClockAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            int secondsFromMidnight = Convert.ToInt32(value[0], CultureInfo.InvariantCulture);
            int daysFromGenesis = Convert.ToInt32(value[1], CultureInfo.InvariantCulture);

            DateTime dtValue = Constants.MetersitDomusNextGenesisDateTime.AddDays(daysFromGenesis).Date.AddSeconds(secondsFromMidnight);

            Value = dtValue;
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                DateTime dtGenesis = Constants.MetersitDomusNextGenesisDateTime;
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