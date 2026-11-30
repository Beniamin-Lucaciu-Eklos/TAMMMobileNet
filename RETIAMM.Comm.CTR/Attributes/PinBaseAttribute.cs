using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public abstract class PinBaseAttribute : CtrFieldBase<string>
    {
        public PinBaseAttribute(CTRObj objID, IDevice device, MicroOperationParam supportedMicroOpeParam, params ModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = ((TerminaleExtraInfo)sr.InternalInfo).PIN.RemoveNullTerminator();
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = ValueForReadingPin(values).Value;
            return descriptiveValue;
        }

        public override string Value { get; protected set; }

        public override CTRWriteModes WriteMode { get { return CTRWriteModes.Register; } }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            byte[] blob;
            string newPin = Value;

            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
                blob = new byte[] { 1, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0 };
                if (newPin != null && newPin.Length > 6)
                    newPin = Value.Substring(0, 6);
                byte[] pin = Encoding.ASCII.GetBytes(newPin ?? string.Empty);
                pin.CopyTo(blob, 1);
            }
            else if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                blob = new byte[] { 0x0, 0x0, 0x0, 0x0 };
                if (newPin != null && newPin.Length > 4)
                    newPin = Value.Substring(0, 4);
                byte[] pin = Encoding.ASCII.GetBytes(newPin ?? string.Empty);
                pin.CopyTo(blob, 0);
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + Device.Model.ProtocolVersion.ToString() + "' for Pin Attribute");

            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }

        protected abstract IDeviceValue<string> ValueForWritingPin(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingPin(IDeviceValues valuesForReading);

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ValueForWritingPin(valuesForWriting).Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ValueForReadingPin(valuesForReading).SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ValueForReadingPin(valuesForReading).SetValue(ValueForWritingPin(valuesForWriting).Value, ValueForWritingPin(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            ValueForReadingPin(valuesForReading).Invalidate(exInvalidate);
        }
    }
}
