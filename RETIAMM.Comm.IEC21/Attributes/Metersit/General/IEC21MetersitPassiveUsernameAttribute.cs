using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
   public class IEC21MetersitPassiveUsernameAttribute  : IEC21MetersitUsernameAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_USN };

        public IEC21MetersitPassiveUsernameAttribute(IDevice device)
            : base(4210, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassiveUsernameAttribute), SupportedModelParams);
        }
    }
}
