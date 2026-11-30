using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;
using System.Text;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class AutoConnectDestination2ListAttribute : AutoConnectDestinationListAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CLIENT2 };

        public AutoConnectDestination2ListAttribute(IDevice device)
            : base(CTRObj.RifTelSAC2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestination2ListAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);

            if (sr.ConfigurazioneCorrente.SacReferences != null
                && sr.ConfigurazioneCorrente.SacReferences.Entries != null
                && sr.ConfigurazioneCorrente.SacReferences.Entries.Count > 0
                && sr.ConfigurazioneCorrente.SacReferences.Entries[0] != null)
            {
                var sre = sr.ConfigurazioneCorrente.SacReferences.Entries[0];
                if (sre.Tipo == Tipo.Sms)
                    this.Value = new RemoteClient(sre.NumTel);
                else if (sre.Tipo == Tipo.Gprs)
                    this.Value = new RemoteClient(sre.IP, sre.Porta);
                else
                    this.Value = new RemoteClient();
            }
            else
                this.Value = new RemoteClient();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Client2.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Client2.SetValue(Value, ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Client2.SetValue(valuesForWriting.Client2.Value, valuesForWriting.Client2.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Client2.Invalidate(exInvalidate);
        }

        public override CTRPacket FetchNextPacketForReading()
        {
            if (!_packetsForReading.WasFilled)
            {
                bool isEcor3 = Device.Model.Name.ToString().StartsWith(DeviceModelNames.METERITALIA_ECOR3.ToString());
                CTRObj rightObjID = isEcor3 ? CTRObj.RifTelSAC4 : ObjID;
                _packetsForReading.Enqueue(PacketBuilder.BuildGetRegisterPacket(Device.Model, rightObjID));
            }

            return _packetsForReading.DequeueOrNull();
        }

        public override GeneralPacket RetrieveSetPacket(bool isFirstSet, bool isLastSet)
        {
            bool isEcor3 = Device.Model.Name == DeviceModelNames.METERITALIA_ECOR3;
            CTRObj objId = isEcor3 ? CTRObj.RifTelSAC4 : ObjID;

            byte[] blob = RemoteClientToByteArray(Value, Device.Model.ProtocolVersion, isEcor3);
            GeneralPacket gp = PacketBuilder.BuildSetPacket(Device.Model, objId, blob, isFirstSet, isLastSet);
            return gp;
        }
    }
}