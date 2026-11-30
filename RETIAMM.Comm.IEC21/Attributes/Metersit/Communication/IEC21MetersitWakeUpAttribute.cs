using RETIAMM.Comm.IEC21.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using System.Globalization;
using RETIAMM.Comm.IEC21.Helpers;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public abstract class IEC21MetersitWakeUpAttribute : IEC21DeviceField<IEC21WakeUpScheduler>
    {
        public IEC21MetersitWakeUpAttribute(int register, int regCount, IDevice device, params ModelParam[] modelParams)
            : base(register, regCount, device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            int secondsFrom2010ToNextCommunication = value[0].TryParseAsInt(CultureInfo.InvariantCulture) ?? 0;
            int secondsInterval = value[1].TryParseAsInt(CultureInfo.InvariantCulture) ?? 0;
            DateTime dtWakeUp = Constants.MetersitDomusNextGenesisDateTime.Date.AddSeconds(secondsFrom2010ToNextCommunication);

            Value = new IEC21WakeUpScheduler(dtWakeUp, secondsInterval);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();

                string secondsFrom2010ToNextCommunication = (Value.WakeUp - Constants.MetersitDomusNextGenesisDateTime).TotalSeconds.ToString(CultureInfo.InvariantCulture);
                tv.Add(Register, secondsFrom2010ToNextCommunication);
                tv.Add(Register + 1, Value.WakeUpIntervalSeconds.ToString(CultureInfo.InvariantCulture));

                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DateTime dtAwakeningTime = valuesForWriting.LocalTime.Value;
            dtAwakeningTime = dtAwakeningTime == DateTime.MinValue 
                               ? (valuesForReading.LocalTime.Value == DateTime.MinValue ? DateTime.Now : valuesForReading.LocalTime.Value) 
                               : dtAwakeningTime;

            int aDayAfter = 1;
            dtAwakeningTime = dtAwakeningTime.AddDays(aDayAfter);

            TimeSpan tsAwakeningTime = valuesForWriting.AwakeningTime1.Value ?? new TimeSpan(0, 0, 0);
            dtAwakeningTime = dtAwakeningTime.Date + tsAwakeningTime;

            int allDaysIntervalSeconds = 86400;

            IEC21WakeUpScheduler scheduler = new IEC21WakeUpScheduler(dtAwakeningTime, allDaysIntervalSeconds);

            SetValue(scheduler);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.SetValue(Value.WakeUp.TimeOfDay, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
        }

        public override IEC21WakeUpScheduler Value { get; protected set; }
    }
}