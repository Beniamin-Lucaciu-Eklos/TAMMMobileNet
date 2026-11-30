using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    // TODO rivedere: la classe Android sembra incompleta
    public class BatteryChangeInfoAttribute : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE };

        public BatteryChangeInfoAttribute(IDevice device)
            : base(CTRObj.SostituzioneBatterie, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BatteryChangeInfoAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            if (sr.InternalInfo.InfoSostituzioneBatteria != null)
                this.Value = string.Empty; // EX999: what is this?
            else
                this.Value = null;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            // TODO this.SetValue(valuesForWriting.SerialNumber.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            // TODO valuesForReading.SerialNumber.SetValue(this.Value, this.ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            // TODO valuesForReading.SerialNumber.SetValue(valuesForWriting.SerialNumber.Value, valuesForWriting.SerialNumber.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            // TODO valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = null; // TODO
            return descriptiveValue;
        }

        public override string Value { get; protected set; }
    }
}