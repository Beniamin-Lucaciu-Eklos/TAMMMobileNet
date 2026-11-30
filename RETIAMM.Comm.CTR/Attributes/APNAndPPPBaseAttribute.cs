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
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public abstract class APNAndPPPBaseAttribute : CtrFieldBase<ApnParameters>
    {
        protected APNAndPPPBaseAttribute(CTRObj objID, IDevice device, MicroOperationParam supportedMicroOpeParam, ModelParam[] supportedModelParams)
            : base(objID, device,  supportedMicroOpeParam, supportedModelParams)
        {
        }

        protected abstract IDeviceValue<string> ValueForReadingApn(IDeviceValues valuesForReading);
        protected abstract IDeviceValue<string> ValueForWritingApn(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingUsername(IDeviceValues valuesForReading);
        protected abstract IDeviceValue<string> ValueForWritingUsername(IDeviceValues valuesForWriting);

        protected abstract IDeviceValue<string> ValueForReadingPassword(IDeviceValues valuesForReading);
        protected abstract IDeviceValue<string> ValueForWritingPassword(IDeviceValues valuesForWriting);

        public override ApnParameters Value { get; protected set; }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            GprsDce apnInfo = ((TerminaleExtraInfo)sr.InternalInfo).gprsDce;
            Value = new ApnParameters
            {
                Hostname = apnInfo.Apn.RemoveNullTerminator(),
                Username = apnInfo.User.RemoveNullTerminator(),
                Password = apnInfo.Password.RemoveNullTerminator()
            };
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ApnParameters newValue = new ApnParameters();

            newValue.Hostname = ValueForWritingApn(valuesForWriting).Value;
            newValue.Username = ValueForWritingUsername(valuesForWriting).Value;
            newValue.Password = ValueForWritingPassword(valuesForWriting).Value;

            SetValue(newValue);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            try
            {
                ValueForReadingApn(valuesForReading).SetValue(Value.Hostname, ValueException);
                ValueForReadingUsername(valuesForReading).SetValue(Value.Username, ValueException);
                ValueForReadingPassword(valuesForReading).SetValue(Value.Password, ValueException);
            }
            catch (ValueExceptionBase ex)
            {
                InvalidateReading(ex, valuesForReading);
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ValueForReadingApn(valuesForReading).SetValue(ValueForWritingApn(valuesForWriting).Value, ValueForWritingApn(valuesForWriting).ValueException);
            ValueForReadingUsername(valuesForReading).SetValue(ValueForWritingUsername(valuesForWriting).Value, ValueForWritingUsername(valuesForWriting).ValueException);
            ValueForReadingPassword(valuesForReading).SetValue(ValueForWritingPassword(valuesForWriting).Value, ValueForWritingPassword(valuesForWriting).ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            ValueForReadingApn(valuesForReading).Invalidate(exInvalidate);
            ValueForReadingUsername(valuesForReading).Invalidate(exInvalidate);
            ValueForReadingPassword(valuesForReading).Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return string.Format("Apn={0} Username={1} Password={2}", values.Apn, values.Username, values.Password); // TODO verify format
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
            byte[] blob = ApnParametersToByteArray(Value);

            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }

        protected byte[] ApnParametersToByteArray(ApnParameters value)
        {
            List<byte> result = new List<byte>();

            if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V2) != 0)
            {
                result.AddRange(Encoding.ASCII.GetBytes(value.Hostname));

                if (!string.IsNullOrEmpty(value.Username))
                {
                    result.Add(0x00);
                    result.AddRange(Encoding.ASCII.GetBytes(value.Username));
                    if (!string.IsNullOrEmpty(value.Password))
                    {
                        result.Add(0x00);
                        result.AddRange(Encoding.ASCII.GetBytes(value.Password));

                    }
                }
                int maxNumberOfByte = 117;
                if (result.Count > maxNumberOfByte)
                    result.RemoveRange(maxNumberOfByte - 1, result.Count - maxNumberOfByte);
            }
            else if ((Device.Model.ProtocolVersion & ProtocolVersions.CTR_ANY_V8) != 0)
            {
                result.Add(0x0);
                result.AddRange(Encoding.ASCII.GetBytes(value.Hostname));

                if (!string.IsNullOrEmpty(value.Username))
                {
                    result.Add(0x00);
                    result.AddRange(Encoding.ASCII.GetBytes(value.Username));
                    if (!string.IsNullOrEmpty(value.Password))
                    {
                        result.Add(0x00);
                        result.AddRange(Encoding.ASCII.GetBytes(value.Password));

                    }
                }
                int maxNumberOfByte = 112;
                if (result.Count > maxNumberOfByte)
                    result.RemoveRange(maxNumberOfByte - 1, result.Count - maxNumberOfByte);
            }
            else
                throw new NotImplementedException("Unsupported ProtocolVersion '" + Device.Model.ProtocolVersion.ToString() + "' for APN PPP Attribute");

            return result.ToArray();
        }
    }
}
