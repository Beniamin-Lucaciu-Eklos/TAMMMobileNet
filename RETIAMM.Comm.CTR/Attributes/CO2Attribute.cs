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
    public class CO2Attribute : CtrFieldBase<float>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CO2 };

        public CO2Attribute(IDevice device)
            : base(CTRObj.CO2C, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CO2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = (float)sr.ConfigurazioneCorrente.VolumeConversion.CO2C.Value;
        }
        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.CO2CTR.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CO2CTR.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CO2CTR.SetValue(valuesForWriting.CO2CTR.Value, valuesForWriting.CO2CTR.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CO2CTR.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.CO2CTR.ValueToString(false);
            return descriptiveValue;
        }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override float Value { get; protected set; }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            int nValue = CtrHelper.GetDecimalValueCount(Value);
            byte[] valueBlob = CtrHelper.GetByteArray(Convert.ToUInt32(Value.ToQualifiedDataDependent()));
            GeneralPacket gp = PacketBuilder.BuildSetPack(Device.Model, ObjID, valueBlob, isFirstSet, isLastSet, nValue);
            return gp;
        }
    }
}
