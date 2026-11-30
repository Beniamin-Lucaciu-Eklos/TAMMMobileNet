using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectDestinationListForPushSetup1UniTS12Attribute : AutoConnectDestinationListForPushSetupBaseUniTS12Attribute
    {        
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_IP_PUSH_SETUP1_UNITS_12 };

        public AutoConnectDestinationListForPushSetup1UniTS12Attribute(IDevice device)
            : base(new byte[] { 0, 1, 25, 9, 0, 255 }, 40, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSDestinationParameters();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForPushSetup1UniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}

