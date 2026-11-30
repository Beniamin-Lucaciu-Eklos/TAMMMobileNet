using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Comm.Ctr.HAL.Helpers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class DeviceStatusAttribute : CtrFieldBase<DeviceStatus>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.UNITS_STATUS };

        public DeviceStatusAttribute(IDevice device)
            : base(CTRObj.StatoDispositivo, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = CtrHelper.RemapStatus(sr.ConfigurazioneCorrente.StatoDispositivo);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Status.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Status.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.Status.ValueToString(false);
            return descriptiveValue;
        }

        public override DeviceStatus Value { get; protected set; }
    }
}