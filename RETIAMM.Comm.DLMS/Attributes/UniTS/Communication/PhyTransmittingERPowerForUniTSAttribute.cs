using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PhyTransmittingERPowerForUniTSAttribute : DLMSAttribute<PM1ERPower>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_TX_ER_POWER };

        public PhyTransmittingERPowerForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 13, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PhyTransmittingERPowerForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            SetValue(new PM1ERPower((byte)((byte)value & 0x3F)));
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PM1TransmittingERPower.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PM1TransmittingERPower.Invalidate(exInvalidate);
        }

        public override PM1ERPower Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }
}
