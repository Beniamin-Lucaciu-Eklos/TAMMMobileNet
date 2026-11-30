using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;
using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute : AutoConnectDestinationListForPushSetupBaseSamgasNBioTGen2UniTSAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_IP_PUSH_SETUP4_NBIOT_SAMGAS_GEN2 };

        public AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute(IDevice device)
            : base(new byte[] { 0, 4, 25, 9, 0, 255 }, 40, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        { }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForPushSetup4SamgasNBioTGen2UniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}

