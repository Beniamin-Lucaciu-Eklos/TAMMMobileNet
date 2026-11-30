using System;
using System.Collections.Generic;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Types.General.Siconia;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSiconia.Communication
{
    public class PushSchedulerOnOrphanStateExecutionTimeForUniTSSiconiaNBIoTAttribute : PushSchedulerOnOrphanStateExecutionTimeForUniTS12Attribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new ModelParam[] SupportedModelParams =
            new ModelParam[] { ModelParam.PUSH_SCHEDULER_FOR_ORPHAN_STATE_SICONIA_NBIOT };

        public PushSchedulerOnOrphanStateExecutionTimeForUniTSSiconiaNBIoTAttribute(IDevice device)
           : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSchedulerOnOrphanStateExecutionTimeForUniTSSiconiaNBIoTAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            List<DLMSPushSchedulerExecutionTime> elements = new List<DLMSPushSchedulerExecutionTime>();

            foreach (object[] arrayElement in (object[])value)
            {
                DLMSPushSchedulerExecutionTime executionTime = new DLMSPushSchedulerExecutionTime((byte[])arrayElement[1], (byte[])arrayElement[0]);
                if (DLMSPushSchedulerExecutionTimeSiconia.IsValidExecutionTimeForNBIoT(executionTime))
                    elements.Add(executionTime);
            }

            this.Value = elements;
        }
    }
}