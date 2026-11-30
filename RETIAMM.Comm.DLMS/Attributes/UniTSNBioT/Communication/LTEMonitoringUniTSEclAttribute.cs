using RETIAMM.Contracts.Devices;
using System;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class LTEMonitoringUniTSEclAttribute : DLMSAttribute<int>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.LTE_ECL_MONITORING };

        public LTEMonitoringUniTSEclAttribute(IDevice device)
            : this(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public LTEMonitoringUniTSEclAttribute(IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(new byte[] { 0, 0, 25, 11, 0, 255 }, 151, 3, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LTEMonitoringUniTSEclAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            Value = Convert.ToInt32(value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.LteEcl.SetValue(Value);
        }

        public override int Value { get; protected set; }
    }
}
