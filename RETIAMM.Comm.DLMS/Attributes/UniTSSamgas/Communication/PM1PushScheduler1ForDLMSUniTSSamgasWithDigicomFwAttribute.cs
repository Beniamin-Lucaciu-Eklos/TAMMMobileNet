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
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class PM1PushScheduler1ForDLMSUniTSSamgasWithDigicomFwAttribute : PushScheduler1ForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_WAKE_UP1;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_WAKE_UP1_SAMGAS_WITH_DIGICOM_FW };
        

        public PM1PushScheduler1ForDLMSUniTSSamgasWithDigicomFwAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1PushScheduler1ForDLMSUniTSSamgasWithDigicomFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            List<DLMSPM1ExecutionTime> elements = ToSamgasWithDigicomFwPM1ExecutionTimes(valuesForWriting);
            base.SetValue(elements);
        }


        private static List<DLMSPM1ExecutionTime> ToSamgasWithDigicomFwPM1ExecutionTimes(IDeviceValues values)
        {
            List<DLMSPM1ExecutionTime> elements = ToPM1ExecutionTimes(values);

            if (elements == null)
                elements = new List<DLMSPM1ExecutionTime>();

            for (int i = elements.Count; i < MaxAllowedElementsCount; i++)
            {
                elements.Add(DLMSPM1ExecutionTime.CreateForDisabledUsingLastJudgmentDate());
            }

            return elements;
        }

    }
}