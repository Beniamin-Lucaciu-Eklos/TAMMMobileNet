using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitActiveUsernameAttribute : IEC21MetersitUsernameAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_USN };

        public IEC21MetersitActiveUsernameAttribute(IDevice device)
            : base(4110, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitActiveUsernameAttribute), SupportedModelParams);
        }
    }
}
