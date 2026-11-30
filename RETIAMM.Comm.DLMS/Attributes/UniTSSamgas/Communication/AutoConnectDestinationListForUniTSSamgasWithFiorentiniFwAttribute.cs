using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public class AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute : AutoConnectDestinationListForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_IP_SAMGAS_WITH_FIORENTINI_FW };
        
        public AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute(IDevice device)
            : base(device)
        {
            UseOctets = false;
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}
