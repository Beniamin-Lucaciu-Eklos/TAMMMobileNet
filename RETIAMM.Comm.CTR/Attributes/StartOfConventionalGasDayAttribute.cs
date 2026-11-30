using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Text;
using System;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class StartOfConventionalGasDayAttribute : CtrFieldBase<TimeSpan?>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // MicroOperationParam.GAS_HOD;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GAS_HOD }; //{ ModelParam.GAS_HOD };

        public StartOfConventionalGasDayAttribute(IDevice device)
            : base(CTRObj.OFG, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(StartOfConventionalGasDayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = new TimeSpan(sr.ConfigurazioneCorrente.OraInizioGiornoGas.Value, 0, 0);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.StartOfConventionalGasDay.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.StartOfConventionalGasDay.SetValue(valuesForWriting.StartOfConventionalGasDay.Value, valuesForWriting.StartOfConventionalGasDay.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.StartOfConventionalGasDay.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.StartOfConventionalGasDay.ValueToString(false);
            return descriptiveValue;
        }

        public override TimeSpan? Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            int hour = Value.HasValue ? Value.Value.Hours : 0;
            byte[] blob = new byte[] { Convert.ToByte(hour) };
            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }
    }
}