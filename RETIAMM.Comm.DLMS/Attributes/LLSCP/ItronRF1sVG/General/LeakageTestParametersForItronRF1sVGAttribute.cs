using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.ItronRF1sVG.General
{
    public class LeakageTestParametersForItronRF1sVGAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LEAKAGE_TEST_DURATION_RW_FLOW_RW };

        public LeakageTestParametersForItronRF1sVGAttribute(IDevice device)
            : base(new byte[] { 0, 0, 96, 4, 2, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {           
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LeakageTestParametersForItronRF1sVGAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.LeakageTestDuration.Value != null && valuesForWriting.LeakageTestDuration.Value.HasValue ? (ushort)valuesForWriting.LeakageTestDuration.Value.Value : (ushort)0);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.SetValue(Value);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.LeakageTestDuration.Invalidate(exInvalidate);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.LeakageTestDuration.SetValue(valuesForWriting.LeakageTestDuration.Value, valuesForWriting.LeakageTestDuration.ValueException);
        }
    }
}
