using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class CurrentIndexOfNonConvertedVolumeUnderAlarmAttribute : CtrFieldBase<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VME };

        public CurrentIndexOfNonConvertedVolumeUnderAlarmAttribute(IDevice device)
            : base(CTRObj.Tot_Vme, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentIndexOfNonConvertedVolumeUnderAlarmAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            MeterReading mr = sr.Letture[0];
            this.Value = Convert.ToDouble(mr.Valore.Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VME.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VME.SetValue(Value, ValueException);
            valuesForReading.VME.UnitMeasure = UnitMeasures.Mc;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.VME.SetValue(valuesForWriting.VME.Value, valuesForWriting.VME.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VME.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.VME.ValueToString(false);
            return descriptiveValue;
        }

        public override double Value { get; protected set; }
    }
}