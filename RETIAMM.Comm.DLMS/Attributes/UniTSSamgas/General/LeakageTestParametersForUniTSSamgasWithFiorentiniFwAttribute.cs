using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.General
{
    public class LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute : LeakageTestParametersForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_SAMGAS_WITH_FIORENTINI_FW };

        public LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {           
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForUniTSSamgasWithFiorentiniFwAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                Value.TestDuration = 360;
                return base.TypedValue;
            }
        }
    }
}
