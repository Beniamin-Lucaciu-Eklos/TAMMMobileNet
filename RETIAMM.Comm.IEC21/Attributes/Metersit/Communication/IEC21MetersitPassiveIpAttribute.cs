using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPassiveIpAttribute : IEC21MetersitIpAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_IP };

        public IEC21MetersitPassiveIpAttribute(IDevice device)
            : base(4230, 10, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassiveIpAttribute), SupportedModelParams);
        }
    }
}
