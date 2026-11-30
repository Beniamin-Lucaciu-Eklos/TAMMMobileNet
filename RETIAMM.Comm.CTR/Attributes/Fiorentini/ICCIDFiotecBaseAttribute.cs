using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts;
using RETIAMM.Comm.Ctr.HAL.Helpers;

namespace RETIAMM.Comm.Ctr.Attributes.Fiorentini
{
    public abstract class ICCIDFiotecBaseAttribute : CtrGetRegisterDeviceField<string>
    {
        public ICCIDFiotecBaseAttribute(CTRObj objID, IDevice device, MicroOperationParam supportedMicroOpeParam, params ModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            Value = ((TerminaleExtraInfo)sr.InternalInfo).CCID;
        }

        public override CTRWriteModes WriteMode { get { return CTRWriteModes.Register; } }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            byte[] blob = Encoding.Default.GetBytes(Value ?? string.Empty);

            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }

        protected abstract IDeviceValue<string> ValueForWritingICCID(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingICCID(IDeviceValues valuesForReading);

        protected abstract String GetSetValue(IDeviceValues valuesForWriting);

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ValueForReadingICCID(valuesForReading).SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ValueForReadingICCID(valuesForReading).SetValue(Value, ValueForWritingICCID(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            ValueForReadingICCID(valuesForReading).Invalidate(exInvalidate);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(GetSetValue(valuesForWriting));
        }
    }
}
