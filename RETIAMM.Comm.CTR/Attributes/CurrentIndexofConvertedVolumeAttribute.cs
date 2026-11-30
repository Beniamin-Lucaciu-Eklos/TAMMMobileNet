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
    public class CurrentIndexOfConvertedVolumeAttribute : CtrFieldBase<double>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VB };

        public CurrentIndexOfConvertedVolumeAttribute(IDevice device)
            : base(CTRObj.Tot_Vb, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentIndexOfConvertedVolumeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            MeterReading mr = sr.Letture[0];
            this.Value = Convert.ToDouble(mr.Valore.Value);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VB.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VB.SetValue(Value, ValueException);
            valuesForReading.VB.UnitMeasure = UnitMeasures.SMc;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.VB.SetValue(valuesForWriting.VB.Value, valuesForWriting.VB.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VB.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.VB.ValueToString(false);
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
            int newTotVb = (int)Value;

            if (newTotVb > 999999999)
                throw new ArgumentException("Value of TotVb exceed max accepted value in ctr standard");

            byte[] valueBlob = ByteExtensions.Swap(BitConverter.GetBytes(newTotVb));
            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, valueBlob, isFirstSet, isLastSet);
            return gp;
        }
    }
}