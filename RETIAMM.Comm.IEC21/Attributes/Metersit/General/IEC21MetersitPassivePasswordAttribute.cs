using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitPassivePasswordAttribute : IEC21MetersitPasswordAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_PWD };

        public IEC21MetersitPassivePasswordAttribute(IDevice device)
            : base(4220, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassivePasswordAttribute), SupportedModelParams);
        }
    }
}
