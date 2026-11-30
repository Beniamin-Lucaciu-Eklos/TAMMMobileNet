using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.General;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Communication
{
    public abstract class AutoConnectCallingWindowBaseAttribute : DLMSAttribute<List<DLMSWindowElement>>
    {
        private const int MaxAllowedWindowElementsCount = 4;
        private int _duration = 5;

        public AutoConnectCallingWindowBaseAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 5, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return GetTypedValue(); } }

        protected TSM.DLMS.TypedValue GetTypedValue()
        {
            TSM.DLMS.TypedValue typedArray;

            if (Value != null && Value.Count > 0)
            {
                List<TSM.DLMS.TypedValue> typedWindowElements = new List<TSM.DLMS.TypedValue>();

                for (int i = 0; i < Value.Count; i++)
                    typedWindowElements.Add(GetTypedWindowElement(Value[i]));

                for (int i = Value.Count; i < MaxAllowedWindowElementsCount; i++)
                    typedWindowElements.Add(GetTypedWindowElement(CreateDisabledWindowElement()));

                typedArray = TSM.DLMS.TypedValue.CreateArray(typedWindowElements.ToArray());
            }
            else
            {
                typedArray = TSM.DLMS.TypedValue.CreateArray();
            }

            return typedArray;
        }

        protected abstract DLMSWindowElement CreateDisabledWindowElement();

        private TSM.DLMS.TypedValue GetTypedWindowElement(DLMSWindowElement windowElement)
        {
            TSM.DLMS.TypedValue startTimeOctets = windowElement.StartTime.GetBytes().ToOctetString();
            TSM.DLMS.TypedValue endTimeOctets = windowElement.EndTime.GetBytes().ToOctetString();
            TSM.DLMS.TypedValue weStructure = TSM.DLMS.TypedValue.CreateStruct(startTimeOctets, endTimeOctets);
            return weStructure;
        }

        protected override void OnAcquireValue(object value)
        {
            List<DLMSWindowElement> windowElements = new List<DLMSWindowElement>();

            foreach (object[] arrayElement in (object[])value)
            {
                DLMSDateTime dtStart = new DLMSDateTime((byte[])arrayElement[0]);
                DLMSDateTime dtEnd = new DLMSDateTime((byte[])arrayElement[1]);

                if (IsValidCallingWindow(dtStart) && IsValidCallingWindow(dtEnd))
                {
                    windowElements.Add(new DLMSWindowElement(dtStart, dtEnd));
                }
            }

            Value = windowElements;
        }

        public void SetValue(int wakeUpDurationMinutes, params TimeSpan?[] times)
        {
            List<DLMSWindowElement> elements = new List<DLMSWindowElement>();

            foreach (TimeSpan? ts in times)
            {
                if (ts != null)
                    elements.Add(DLMSWindowElement.CreateForEveryDay(ts.Value, wakeUpDurationMinutes));
            }

            for (int i = elements.Count; i < MaxAllowedWindowElementsCount; i++)
            {
                elements.Add(CreateDisabledWindowElement());
            }

            base.SetValue(elements);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            _duration = valuesForWriting.WakeUpDurationMinutes.Value ?? valuesForWriting.Model.WakeUpDurationMinutesOrDefault;
            SetValue(_duration, valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime4.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.WakeUpDurationMinutes.SetValue(IsValid ? FirstWindowDurationOrDefault(valuesForReading.Model) : (int?)null, ValueException);

            Action<IDeviceValue<TimeSpan?>, DLMSWindowElement> assignAwakeningTime = (ts, we) =>
            {
                ts.SetValue(IsValid ? we.With(x => x.AsTimeSpan) : null, ValueException);
            };

            assignAwakeningTime(valuesForReading.AwakeningTime1, Value.With(x => x.Count > 0 ? x[0] : null));
            assignAwakeningTime(valuesForReading.AwakeningTime2, Value.With(x => x.Count > 1 ? x[1] : null));
            assignAwakeningTime(valuesForReading.AwakeningTime3, Value.With(x => x.Count > 2 ? x[2] : null));
            assignAwakeningTime(valuesForReading.AwakeningTime4, Value.With(x => x.Count > 3 ? x[3] : null));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            valuesForReading.AwakeningTime2.SetValue(valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime2.ValueException);
            valuesForReading.AwakeningTime3.SetValue(valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime3.ValueException);
            valuesForReading.AwakeningTime4.SetValue(valuesForWriting.AwakeningTime4.Value, valuesForWriting.AwakeningTime4.ValueException);
            valuesForReading.WakeUpDurationMinutes.SetValue(_duration, null);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime2.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime3.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime4.Invalidate(exInvalidate);
            valuesForReading.WakeUpDurationMinutes.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            StringBuilder sbValue = new StringBuilder();

            values.AwakeningTimes.Each(x =>
            {
                if (x != null)
                    sbValue.AppendWithSeparator(x.With(y => y.ToString()), DLMSDescriptionsHelper.ValuesSeparator);
            });

            return sbValue.ToString();
        }

        public override List<DLMSWindowElement> Value { get; protected set; }

        private TimeSpan? FirstWindowStartValue
        {
            get
            {
                TimeSpan? firstValue = Value.With(x => x.FirstOrDefault()).With(x => new TimeSpan(x.StartTime.Value.Hour, x.StartTime.Value.Minute, x.StartTime.Value.Second));
                return firstValue;
            }
        }

        private TimeSpan? FirstWindowEndValue
        {
            get
            {
                TimeSpan? endValue = Value.With(x => x.FirstOrDefault()).With(x => new TimeSpan(x.EndTime.Value.Hour, x.EndTime.Value.Minute, x.EndTime.Value.Second));
                return endValue;
            }
        }

        private int FirstWindowDurationOrDefault(IDeviceModel model)
        {
            int duration;

            TimeSpan? startValue = FirstWindowStartValue;
            TimeSpan? endValue = FirstWindowEndValue;

            if (startValue != null && endValue != null)
                duration = Convert.ToInt32((endValue.Value - startValue.Value).TotalMinutes, CultureInfo.InvariantCulture);
            else
                duration = model.WakeUpDurationMinutesOrDefault;

            return duration;
        }

        public override bool IsValid { get { return ValueException == null && Value != null && Value.Count > 0 && Value.Count <= MaxAllowedWindowElementsCount; } }

        private static bool IsValidCallingWindow(DLMSDateTime cw)
        {

            return cw.IsNotSpecifiedYear
                && cw.IsNotSpecifiedMonth
                && cw.IsNotSpecifiedDay
                && !cw.Missing.HasFlag(DLMSDateTimeMissing.Hour)
                && !cw.Missing.HasFlag(DLMSDateTimeMissing.Minute);


        }
    }
}