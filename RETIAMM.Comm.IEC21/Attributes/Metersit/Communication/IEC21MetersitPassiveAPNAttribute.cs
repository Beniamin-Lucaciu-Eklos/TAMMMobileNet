using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
   public class IEC21MetersitPassiveAPNAttribute : IEC21MetersitAPNAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN };

        public IEC21MetersitPassiveAPNAttribute(IDevice device)
            : base(4200, 10, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassiveAPNAttribute), SupportedModelParams);
        }
    }
}
