using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPassivePortAttribute : IEC21MetersitPortAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_PORT };

        public IEC21MetersitPassivePortAttribute(IDevice device)
            : base(4250, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassivePortAttribute), SupportedModelParams);
        }
    }
}