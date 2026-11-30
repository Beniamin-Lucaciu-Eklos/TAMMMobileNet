using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Comm.Ctr.HAL.Common;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class PDRAttribute : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PDR };

        private enum AcknowledgeStatus
        {
            None,
            Indentified,
            Authenticated
        }

        private AcknowledgeStatus _acknowledgeStatus;
        private byte[] _puk;
        private CTRV2IdentifAnsw _identifAnsw;

        public MeterInfo MeterInfo { get; protected set; }

        public PDRAttribute(IDevice device)
            : base(CTRObj.Pdr, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            _identifAnsw = new CTRV2IdentifAnsw();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PDRAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            List<CTRPacket> answers = (List<CTRPacket>)value;

            switch (_acknowledgeStatus)
            {
                case AcknowledgeStatus.None:
                    StrategyResult sr = PacketParser.ParseIdentificationPackets(answers, Device.Model);
                    _identifAnsw = (CTRV2IdentifAnsw)sr.LastIdentificationAnswer;
                    Value = sr.CODUTE;
                    MeterInfo = sr.MeterInfo;
                    _acknowledgeStatus = AcknowledgeStatus.Indentified;
                    break;

                case AcknowledgeStatus.Indentified:
                    CTRV2AuthentAnsw authentData = new CTRV2AuthentAnsw(answers[1].packetData);
                    _acknowledgeStatus = AcknowledgeStatus.Authenticated;
                    break;

                case AcknowledgeStatus.Authenticated:
                    _acknowledgeStatus = AcknowledgeStatus.None;
                    break;

                default:
                    throw new ArgumentException("Invalid AcknowledgeStatus");
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.MeteringPointID.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.MeteringPointID.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.MeteringPointID.SetValue(valuesForWriting.MeteringPointID.Value, valuesForWriting.MeteringPointID.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MeteringPointID.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.MeteringPointID.Value;
            return descriptiveValue;
        }

        public override CTRPacket FetchNextPacketForReading()
        {
            CTRBaseStrategy strategy = CtrHelper.GetStrategy(Device.Model);

            switch (_acknowledgeStatus)
            {
                case AcknowledgeStatus.None:

                    _puk = CtrHelper.GeneratePuk();

                    CTRPacket packetIdentification = PacketBuilder.BuildIdentificationPacket(Device.Model, _puk);
                    _packetsForReading.Enqueue(packetIdentification);
                    break;

                case AcknowledgeStatus.Indentified:
                    if ((Device.Model.ProtocolVersion & Contracts.Comm.Layers.ProtocolVersions.CTR_ANY_V2) != 0)
                    {
                        CTRPacket packetAuthentication = PacketBuilder.BuildAuthenticationPacketForV2(Device.Model, _puk, _identifAnsw);
                        _packetsForReading.Enqueue(packetAuthentication);
                    }
                    break;

                case AcknowledgeStatus.Authenticated:
                    break;

                default:
                    throw new ArgumentException("Invalid AcknowledgeStatus");
            }

            return _packetsForReading.DequeueOrNull();
        }

        public override string Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.Register;
            }
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            byte[] blob = StringByteHelper.NumericStringToBCD(Value ?? string.Empty);
            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, ObjID, blob, isFirstSet, isLastSet);
            return gp;
        }
    }
}