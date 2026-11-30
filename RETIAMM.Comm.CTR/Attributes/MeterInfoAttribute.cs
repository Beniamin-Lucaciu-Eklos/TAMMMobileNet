using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class MeterInfoAttribute : CtrFieldBase<MeterInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        public static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CTR_ALL_PAR };

        public MeterInfoAttribute(IDevice device)
            : base(CTRObj.ALL_PA, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MeterInfoAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = sr.MeterInfo;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            try
            {
                if (Value != null)
                {
                    valuesForReading.FirmwareVersion.SetValue(Value.VF, this.ValueException);
                    valuesForReading.DeviceID.SetValue(Value.CIA, this.ValueException);
                    valuesForReading.ManufacturerID.SetValue(Value.CCA, this.ValueException);
                }
            }
            catch (ValueExceptionBase ex)
            {
                InvalidateReading(ex, valuesForReading);
                throw ex;
            }
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.FirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            // TODO
            return string.Empty;
        }

        public override MeterInfo Value { get; protected set; }
    }
}