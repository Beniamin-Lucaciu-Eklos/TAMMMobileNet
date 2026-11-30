using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using RETIAMM.Comm.Dlms.Types.General.Samgas;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute
        : PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute
    {
        protected static new readonly ModelParam[] SupportedModelParams =
            new ModelParam[] { ModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE_SAMGAS_WITH_FIORENTINI_FW };
        private const int MaxAllowedWindowElementsCount = 4;

        public PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnOrphanStateExecutionTimeForUniTS12SamgasWithFiorentiniFwAttribute),
                SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override TSM.DLMS.TypedValue GetTypedValue()
        {
            TSM.DLMS.TypedValue typedArray;
            List<TSM.DLMS.TypedValue> typedStructures = new List<TSM.DLMS.TypedValue>();

            if (Value != null && Value.Count > 0)
                Value.Each(element => typedStructures.Add(new DLMSPushSchedulerExecutionTimeSamgas(element.Value).GetFiorentiniFwTypedValue()));

            for (int i = typedStructures.Count; i < MaxAllowedWindowElementsCount; i++)
                typedStructures.Add(new DLMSPushSchedulerExecutionTimeSamgas(new PushSchedulerExecutionTime()).GetFiorentiniFwTypedValue());

            typedArray = TSM.DLMS.TypedValue.CreateArray(typedStructures.ToArray());

            return typedArray;
        }
    }
}
