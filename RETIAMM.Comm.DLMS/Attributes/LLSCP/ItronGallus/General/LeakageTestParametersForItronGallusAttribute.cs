using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronGallus.General
{
    public class LeakageTestParametersForItronGallusAttribute : LeakageTestParametersForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW };

        public LeakageTestParametersForItronGallusAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {           
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSLeakageTestParameters leakageTestParameters = new DLMSLeakageTestParameters();
            ushort gasFlow = valuesForWriting.LeakageGasFlow.Value != null && valuesForWriting.LeakageGasFlow.Value.HasValue ? (ushort)valuesForWriting.LeakageGasFlow.Value.Value : (ushort)0;

            if (gasFlow < 3)
                gasFlow = 3;
            else if (gasFlow > 30)
                gasFlow = 30;

            leakageTestParameters.GasFlow = gasFlow;
            leakageTestParameters.TestDuration = valuesForWriting.LeakageTestDuration.Value != null && valuesForWriting.LeakageTestDuration.Value.HasValue ? (ushort)valuesForWriting.LeakageTestDuration.Value.Value : (ushort)60;


            SetValue(leakageTestParameters);
        }
    }
}
