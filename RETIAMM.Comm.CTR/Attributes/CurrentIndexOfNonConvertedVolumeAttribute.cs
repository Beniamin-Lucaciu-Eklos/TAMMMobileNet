using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class CurrentIndexOfNonConvertedVolumeAttribute : CtrFieldBase<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VM };

        public CurrentIndexOfNonConvertedVolumeAttribute(IDevice device)
            : base(CTRObj.Tot_Vm, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentIndexOfNonConvertedVolumeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            MeterReading mr = sr.Letture[0];
            this.Value = Convert.ToDouble(mr.Valore.Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VM.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VM.SetValue(Value, ValueException);
            valuesForReading.VM.UnitMeasure = UnitMeasures.Mc;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.VM.SetValue(valuesForWriting.VM.Value, valuesForWriting.VM.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VM.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.VM.ValueToString(false);
            return descriptiveValue;
        }

        public override double Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            int newTotVm = (int)Value;

            if (newTotVm > 999999999)
                throw new ArgumentException("Value of TotVm exceed max accepted value in ctr standard");

            byte[] valueBlob = ByteExtensions.Swap(BitConverter.GetBytes(newTotVm));
            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, valueBlob, isFirstSet, isLastSet);
            return gp;
        }
    }
}