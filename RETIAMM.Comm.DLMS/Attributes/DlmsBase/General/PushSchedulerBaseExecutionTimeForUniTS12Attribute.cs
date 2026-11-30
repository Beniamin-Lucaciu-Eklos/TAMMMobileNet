using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.General
{
    public abstract class PushSchedulerBaseExecutionTimeForUniTS12Attribute : DLMSAttribute<List<DLMSPushSchedulerExecutionTime>>
    {
        protected const int MaxAllowedElementsCount = 4;

        public PushSchedulerBaseExecutionTimeForUniTS12Attribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return GetTypedValue(); } }

        protected virtual TSM.DLMS.TypedValue GetTypedValue()
        {
            TSM.DLMS.TypedValue typedArray;

            if (Value.With(x => x.Count) > 0)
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

        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime1(IDeviceValues values, bool forWriting);
        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime2(IDeviceValues values, bool forWriting);
        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime3(IDeviceValues values, bool forWriting);
        public abstract IDeviceValue<PushSchedulerExecutionTime> GetExecutionTime4(IDeviceValues values, bool forWriting);

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            List<DLMSPushSchedulerExecutionTime> values = new List<DLMSPushSchedulerExecutionTime>();
            IDeviceValue<PushSchedulerExecutionTime> et1 = GetExecutionTime1(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> et2 = GetExecutionTime2(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> et3 = GetExecutionTime3(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> et4 = GetExecutionTime4(valuesForWriting, true);

            if (et1 != null && et1.IsValid && et1.Value != null)
                values.Add(new DLMSPushSchedulerExecutionTime(et1.Value));

            if (et2 != null && et2.IsValid && et2.Value != null)
                values.Add(new DLMSPushSchedulerExecutionTime(et2.Value));

            if (et3 != null && et3.IsValid && et3.Value != null)
                values.Add(new DLMSPushSchedulerExecutionTime(et3.Value));

            if (et4 != null && et4.IsValid && et4.Value != null)
                values.Add(new DLMSPushSchedulerExecutionTime(et4.Value));

            SetValue(values);
        }

        protected override void OnAcquireValue(object value)
        {
            List<DLMSPushSchedulerExecutionTime> elements = new List<DLMSPushSchedulerExecutionTime>();

            foreach (object[] arrayElement in (object[])value)
            {
                DLMSPushSchedulerExecutionTime executionTime = new DLMSPushSchedulerExecutionTime((byte[])arrayElement[1], (byte[])arrayElement[0]);
                if (executionTime.IsValidExecutionTime())
                    elements.Add(executionTime);
            }

            this.Value = elements;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            Action<IDeviceValue<PushSchedulerExecutionTime>, DLMSPushSchedulerExecutionTime> assignExecutionTime = new Action<IDeviceValue<PushSchedulerExecutionTime>, DLMSPushSchedulerExecutionTime>((ts, et) =>
            {
                ts.SetValue(IsValid ? et.With(x => x.Value) : null, ValueException);
            });
            IDeviceValue<PushSchedulerExecutionTime> et1 = GetExecutionTime1(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> et2 = GetExecutionTime2(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> et3 = GetExecutionTime3(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> et4 = GetExecutionTime4(valuesForReading, false);

            assignExecutionTime(et1, Value.With(x => x.Count > 0 ? x[0] : null));
            assignExecutionTime(et2, Value.With(x => x.Count > 1 ? x[1] : null));
            assignExecutionTime(et3, Value.With(x => x.Count > 2 ? x[2] : null));
            assignExecutionTime(et4, Value.With(x => x.Count > 3 ? x[3] : null));
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            IDeviceValue<PushSchedulerExecutionTime> ret1 = GetExecutionTime1(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> ret2 = GetExecutionTime2(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> ret3 = GetExecutionTime3(valuesForReading, false);
            IDeviceValue<PushSchedulerExecutionTime> ret4 = GetExecutionTime4(valuesForReading, false);

            IDeviceValue<PushSchedulerExecutionTime> wet1 = GetExecutionTime1(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> wet2 = GetExecutionTime2(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> wet3 = GetExecutionTime3(valuesForWriting, true);
            IDeviceValue<PushSchedulerExecutionTime> wet4 = GetExecutionTime4(valuesForWriting, true);

            ret1.SetValue(wet1.Value, wet1.ValueException);
            ret2.SetValue(wet2.Value, wet2.ValueException);
            ret3.SetValue(wet3.Value, wet3.ValueException);
            ret4.SetValue(wet4.Value, wet4.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            GetExecutionTime1(valuesForReading, false).Invalidate(exInvalidate);
            GetExecutionTime2(valuesForReading, false).Invalidate(exInvalidate);
            GetExecutionTime3(valuesForReading, false).Invalidate(exInvalidate);
            GetExecutionTime4(valuesForReading, false).Invalidate(exInvalidate);
        }

        public override List<DLMSPushSchedulerExecutionTime> Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException == null && Value != null && Value.Count > 0 && Value.Count <= MaxAllowedElementsCount; } }
    }
}
