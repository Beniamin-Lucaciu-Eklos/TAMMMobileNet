using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;

namespace RETIAMM.Comm.Ctr.Methods
{
    public abstract class BatteryChangeMethod : CtrFieldBase<BatteryChangeSettings>
    {
        protected int BATTERY_NOT_IMPLEMENTED = -1;

        public BatteryChangeMethod(CTRObj objID, IDevice device, MicroOperationParam microoperation, ModelParam[] supportedModelParams)
            : base(objID, device, microoperation, supportedModelParams)
        {
        }

        protected abstract int M1Type { get; }

        protected abstract int M2Type { get; }

        protected abstract int M3Type { get; }

        protected abstract int M4Type { get; }

        protected abstract int M1Number { get; }

        protected abstract int M2Number { get; }

        protected abstract int M3Number { get; }

        protected abstract int M4Number { get; }

        protected override void OnAcquireValue(object value)
        {
            //nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.BatteryChangeSettings != null && valuesForWriting.BatteryChangeSettings.Value != null)
                SetValue(valuesForWriting.BatteryChangeSettings.Value);
            else
                SetValue(new BatteryChangeSettings());
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = string.Empty;
            return descriptiveValue;
        }

        public override BatteryChangeSettings Value { get; protected set; }

        //public override BaseStrategy.Request FetchStrategyResult(StrategyResult sr)
        //{
        //    InfoSostituzioneBatterie[] infoSostituzioneBatterie = new InfoSostituzioneBatterie[4];
        //    bool changeM1 = Value[Battery.M1] != null && Value[Battery.M1].Authorization;
        //    int typeM1 = M1Type;
        //    int nM1 = M1Number;
        //    if (!changeM1 || typeM1 == BATTERY_NOT_IMPLEMENTED)
        //        typeM1 = nM1 = 0;
        //    infoSostituzioneBatterie[0] = new InfoSostituzioneBatterie((uint)nM1, (uint)typeM1);

        //    bool changeM2 = Value[Battery.M2] != null && Value[Battery.M2].Authorization;
        //    int typeM2 = M2Type;
        //    int nM2 = M2Number;
        //    if (!changeM2 || typeM2 == BATTERY_NOT_IMPLEMENTED)
        //        typeM2 = nM2 = 0;
        //    infoSostituzioneBatterie[1] = new InfoSostituzioneBatterie((uint)nM2, (uint)typeM2);

        //    bool changeM3 = Value[Battery.M3] != null && Value[Battery.M3].Authorization;
        //    int typeM3 = M3Type;
        //    int nM3 = M3Number;
        //    if (!changeM3 || typeM3 == BATTERY_NOT_IMPLEMENTED)
        //        typeM3 = nM3 = 0;
        //    infoSostituzioneBatterie[2] = new InfoSostituzioneBatterie((uint)nM3, (uint)typeM3);

        //    bool changeM4 = Value[Battery.M4] != null && Value[Battery.M4].Authorization;
        //    int typeM4 = M4Type;
        //    int nM4 = M4Number;
        //    if (!changeM4 || typeM4 == BATTERY_NOT_IMPLEMENTED)
        //        typeM4 = nM4 = 0;
        //    infoSostituzioneBatterie[3] = new InfoSostituzioneBatterie((uint)nM4, (uint)typeM4);

        //    sr.InternalInfo.InfoSostituzioneBatteria = infoSostituzioneBatterie;
        //    return BaseStrategy.Request.SetChangeBatteriesInfo;
        //}

        public override List<CTRPacket> RetrieveExecPacket()
        {
            bool changeM1 = Value.ContainsKey(Batteries.M1) && Value[Batteries.M1] != null && Value[Batteries.M1].Authorization;
            int typeM1 = M1Type;
            int nM1 = M1Number;
            if (!changeM1 || typeM1 == BATTERY_NOT_IMPLEMENTED)
                typeM1 = nM1 = 0;
            string infoM1 = typeM1 + ";" + nM1;

            bool changeM2 = Value.ContainsKey(Batteries.M2) && Value[Batteries.M2] != null && Value[Batteries.M2].Authorization;
            int typeM2 = M2Type;
            int nM2 = M2Number;
            if (!changeM2 || typeM2 == BATTERY_NOT_IMPLEMENTED)
                typeM2 = nM2 = 0;
            string infoM2 = typeM2 + ";" + nM2;

            bool changeM3 = Value.ContainsKey(Batteries.M3) && Value[Batteries.M3] != null && Value[Batteries.M3].Authorization;
            int typeM3 = M3Type;
            int nM3 = M3Number;
            if (!changeM3 || typeM3 == BATTERY_NOT_IMPLEMENTED)
                typeM3 = nM3 = 0;
            string infoM3 = typeM3 + ";" + nM3;

            bool changeM4 = Value.ContainsKey(Batteries.M4) && Value[Batteries.M4] != null && Value[Batteries.M4].Authorization;
            int typeM4 = M4Type;
            int nM4 = M4Number;
            if (!changeM4 || typeM4 == BATTERY_NOT_IMPLEMENTED)
                typeM4 = nM4 = 0;
            string infoM4 = typeM4 + ";" + nM4;

            string infos = infoM1 + "|" + infoM2 + "|" + infoM3 + "|" + infoM4;

            return PacketBuilder.BuildExecPackets(Device.Model, infos, ObjID);
        }
    }
}