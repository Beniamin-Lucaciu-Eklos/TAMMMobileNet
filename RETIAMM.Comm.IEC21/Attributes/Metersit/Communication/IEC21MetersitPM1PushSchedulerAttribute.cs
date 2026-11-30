using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPM1PushSchedulerAttribute : IEC21MetersitWakeUpAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_WAKE_UP1 };

        public IEC21MetersitPM1PushSchedulerAttribute(IDevice device)
            : base(7100, 2, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPM1PushSchedulerAttribute), SupportedModelParams);
        }
    }
}