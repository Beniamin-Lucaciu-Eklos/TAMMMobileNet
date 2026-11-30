using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using TSM;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class PushSchedulerBaseAttribute : DLMSAttribute<List<DLMSPM1ExecutionTime>>
    {
        protected const int MaxAllowedElementsCount = 4;

        public PushSchedulerBaseAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, ModelParam[] modelParams)
           : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return GetTypedValue(); } }

        protected TSM.DLMS.TypedValue GetTypedValue()
        {
            TSM.DLMS.TypedValue typedArray;

            if (Value != null && Value.Count > 0)
            {
                List<TSM.DLMS.TypedValue> typedStructures = new List<TSM.DLMS.TypedValue>();
                Value.Each(element => typedStructures.Add(element.GetTypedValue()));
                typedArray = TSM.DLMS.TypedValue.CreateArray(typedStructures.ToArray());
            }
            else
            {
                typedArray = TSM.DLMS.TypedValue.CreateArray();
            }

            return typedArray;
        }

        protected override void OnAcquireValue(object value)
        {
            List<DLMSPM1ExecutionTime> elements = new List<DLMSPM1ExecutionTime>();

            foreach (object[] arrayElement in (object[])value)
            {
                DLMSPM1ExecutionTime executionTime = new DLMSPM1ExecutionTime((byte[])arrayElement[1], (byte[])arrayElement[0]);
                elements.Add(executionTime);
            }

            this.Value = elements;
        }

        public void SetValue(IDeviceValues values)
        {
            List<DLMSPM1ExecutionTime> elements = ToPM1ExecutionTimes(values);
            base.SetValue(elements);
        }

        public static List<DLMSPM1ExecutionTime> ToPM1ExecutionTimes(IDeviceValues values)
        {
            List<DLMSPM1ExecutionTime> elements = new List<DLMSPM1ExecutionTime>();

            foreach (IDeviceValue<TimeSpan?> ts in values.AwakeningTimes)
            {
                if (ts.Value != null)
                    elements.Add(DLMSPM1ExecutionTime.CreateForEveryDay(ts.Value.Value));
            }

            return elements;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            Action<IDeviceValue<TimeSpan?>, DLMSPM1ExecutionTime> assignPushTime = new Action<IDeviceValue<TimeSpan?>, DLMSPM1ExecutionTime>((ts, et) =>
            {
                ts.SetValue(IsValid ? et.With(x => x.Value.ExtractTime()) : null, ValueException);
            });

            assignPushTime(valuesForReading.AwakeningTime1, Value.With(x => x.Count > 0 ? x[0] : null));
            assignPushTime(valuesForReading.AwakeningTime2, Value.With(x => x.Count > 1 ? x[1] : null));
            assignPushTime(valuesForReading.AwakeningTime3, Value.With(x => x.Count > 2 ? x[2] : null));
            assignPushTime(valuesForReading.AwakeningTime4, Value.With(x => x.Count > 3 ? x[3] : null));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.AwakeningTime1.SetValue(valuesForWriting.AwakeningTime1.Value, valuesForWriting.AwakeningTime1.ValueException);
            valuesForReading.AwakeningTime2.SetValue(valuesForWriting.AwakeningTime2.Value, valuesForWriting.AwakeningTime2.ValueException);
            valuesForReading.AwakeningTime3.SetValue(valuesForWriting.AwakeningTime3.Value, valuesForWriting.AwakeningTime3.ValueException);
            valuesForReading.AwakeningTime4.SetValue(valuesForWriting.AwakeningTime4.Value, valuesForWriting.AwakeningTime4.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.AwakeningTime1.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime2.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime3.Invalidate(exInvalidate);
            valuesForReading.AwakeningTime4.Invalidate(exInvalidate);
        }

        public override List<DLMSPM1ExecutionTime> Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException == null && Value != null && Value.Count > 0 && Value.Count <= MaxAllowedElementsCount; } }
    }
}