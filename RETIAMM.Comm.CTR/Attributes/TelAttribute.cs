using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Text;
using System;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public abstract class TelAttribute : CtrFieldBase<string>
    {
        public TelAttribute(CTRObj objID, IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(objID, device, supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            if (sr.ConfigurazioneCorrente.ServerReferences != null
                && sr.ConfigurazioneCorrente.ServerReferences.Entries != null
                && sr.ConfigurazioneCorrente.ServerReferences.Entries.Count > 0
                && sr.ConfigurazioneCorrente.ServerReferences.Entries[0] != null)
            {
                this.Value = sr.ConfigurazioneCorrente.ServerReferences.Entries[0].NumTel;
            }
            else
                this.Value = null;
        }

        public override string Value { get; protected set; }


        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public static byte[] TelephoneNumberToByteArray(string telNumber, ProtocolVersions protocolVersion)
        {
            byte[] result;

            if ((protocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
                result = new byte[21];
                for (int i = 0; i < result.Length; i++)
                    result[i] = 0x00;
                byte[] telNumberByteArray = Encoding.ASCII.GetBytes(telNumber);

                int index = 0;
                result[index] = 0x03;

                for (int j = 0; j < System.Math.Min(14, telNumberByteArray.Length); j++)
                {
                    result[++index] = telNumberByteArray[j];
                }
            }
            else if ((protocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                result = new byte[22];
                for (int i = 0; i < result.Length; i++)
                    result[i] = 0x00;
                byte[] telNumberByteArray = Encoding.ASCII.GetBytes(telNumber);

                int index = 0;
                result[index] = 0x03;

                for (int j = 0; j < System.Math.Min(16, telNumberByteArray.Length); j++)
                {
                    result[++index] = telNumberByteArray[j];
                }
                result[17] = 0x01;
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + protocolVersion.ToString() + "' for Tel Attribute");

            return result;
        }

        protected abstract IDeviceValue<string> ValueForWritingTel(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingTel(IDeviceValues valuesForReading);

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ValueForWritingTel(valuesForWriting).Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ValueForReadingTel(valuesForReading).SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ValueForReadingTel(valuesForReading).SetValue(ValueForWritingTel(valuesForWriting).Value, ValueForWritingTel(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            ValueForReadingTel(valuesForReading).Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = ValueForReadingTel(values).Value;
            return descriptiveValue;
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            byte[] blob = TelephoneNumberToByteArray(Value ?? string.Empty, Device.Model.ProtocolVersion);
            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }
    }
}