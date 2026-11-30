using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitActivePasswordAttribute : IEC21MetersitPasswordAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_PWD };

        public IEC21MetersitActivePasswordAttribute(IDevice device)
            : base(4120, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitActivePasswordAttribute), SupportedModelParams);
        }
    }
}
