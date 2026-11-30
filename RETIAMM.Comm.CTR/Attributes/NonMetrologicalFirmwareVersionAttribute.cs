using System;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    // Android CTRFirmwareNonMetrologicalVersionDeviceField
    public class NonMetrologicalFirmwareVersionAttribute : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_NM };

        public NonMetrologicalFirmwareVersionAttribute(IDevice device)
            : base(CTRObj.VFA, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = sr.InternalInfo.internalSoftware.VFA;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.NonMetrologicalFirmwareVersion.Value;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }
    }
}