using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class SbloccaSigilloTaraturaSostituzioneModuliMethod : CtrFieldBase<string>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE_FIORENTINI_HM };

        protected const Sigilli sigillo = Sigilli.FioTecTaraturaESostituzioneModuli;

        public SbloccaSigilloTaraturaSostituzioneModuliMethod(IDevice device)
            : base(CTRObj.Undefined, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(SbloccaSigilloTaraturaSostituzioneModuliMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        public override string Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(string.Empty);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

        }

        //public override BaseStrategy.Request FetchStrategyResult(StrategyResult sr)
        //{
        //    sr.InternalInfo.wEventiDaCancellare = 0xffff;
        //    return BaseStrategy.Request.ResetCodaEventi;
        //}

        public override List<CTRPacket> RetrieveExecPacket()
        {
            return PacketBuilder.BuildSbloccaSigilloPacket(this.Device.Model, sigillo).ToListEx();
        }
    }
}