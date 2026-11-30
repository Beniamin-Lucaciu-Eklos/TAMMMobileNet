using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSMeterItalia.General
{
    public class LeakageTestParametersForUniTSMeterItaliaAttribute : LeakageTestParametersForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LEAKAGE_TEST_DURATION_R_FLOW_RW_METERITALIA };

        private const ushort DefaultTestDuration = 48; 

        public LeakageTestParametersForUniTSMeterItaliaAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {           
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForUniTSMeterItaliaAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort testDuration = valuesForWriting.LeakageTestDuration.Value != null && valuesForWriting.LeakageTestDuration.Value.HasValue ? 
                (ushort)valuesForWriting.LeakageTestDuration.Value.Value : 
                DefaultTestDuration;

            valuesForWriting.LeakageTestDuration.SetValue(testDuration);

            base.SetValue(valuesForReading, valuesForWriting);
        }
    }
}
