using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes.Fiorentini
{
    public class SNFiotecAttribute : CtrGetRegisterDeviceField<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SN_FIOTEC };

        public SNFiotecAttribute(IDevice device)
            : base(CTRObj.FiotecMatricolaDCE, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SNFiotecAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            base.OnAcquireValue(value);

            StrategyResult sr = OnAcquireRegisterValue(value as List<CTRPacket>);
            Value = sr.MeterInfo.CCODE;
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.SerialNumber.Value;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SerialNumber.SetValue(valuesForWriting.SerialNumber.Value, valuesForWriting.SerialNumber.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.SerialNumber.Invalidate(exInvalidate);
        }
    }
}
