using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class PulseWeightVMAttribute : CtrFieldBase<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PULSE_WEIGHT_VM };

        public PulseWeightVMAttribute(IDevice device)
            : base(CTRObj.Imp_Vm, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PulseWeightVMAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = (float)sr.ConfigurazioneCorrente.ConfigParameters.Imp_Vm.Value;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.PulseWeightVM.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PulseWeightVM.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.PulseWeightVM.ValueToString(false);
            return descriptiveValue;
        }

        public override float Value { get; protected set; }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.PulseWeightVM.Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.PulseWeightVM.SetValue(valuesForWriting.PulseWeightVM.Value, valuesForWriting.PulseWeightVM.ValueException);
        }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            int nValue = CtrHelper.GetDecimalValueCount(Value);
            byte[] valueBlob = CtrHelper.GetByteArray(Convert.ToUInt32(Value.ToQualifiedDataDependent()));
            GeneralPacket gp = PacketBuilder.BuildSetPack(Device.Model, ObjID, valueBlob, isFirstSet, isLastSet, nValue);
            return gp;
        }

    }
}

