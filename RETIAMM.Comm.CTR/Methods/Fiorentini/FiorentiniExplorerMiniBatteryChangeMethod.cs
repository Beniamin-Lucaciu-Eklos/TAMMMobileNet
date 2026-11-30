using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Ctr.Methods.Fiorentini
{
    public class FiorentiniExplorerMiniBatteryChangeMethod : BatteryChangeMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE_FIORENTINI_EXPLORER_MINI };

        protected const CTRObj ObjId = CTRObj.SostituzioneBatterieXpPf;

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(FiorentiniExplorerMiniBatteryChangeMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public FiorentiniExplorerMiniBatteryChangeMethod(IDevice device)
            : base(ObjId, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new BatteryChangeSettings();
        }

        protected override int M1Number
        {
            get
            {
                return 1;
            }
        }

        protected override int M1Type
        {
            get
            {
                return 1;
            }
        }

        protected override int M2Number
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M2Type
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M3Number
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M3Type
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M4Number
        {
            get
            {
                BatteryTypes batteryType = Value.ContainsKey(Batteries.M4) && Value[Batteries.M4] != null
                                            ? Value[Batteries.M4].BatteryType : BatteryTypes.Single;
                return batteryType == BatteryTypes.Double ? 2 : 1;
            }
        }

        protected override int M4Type
        {
            get
            {
                return 1;
            }
        }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }
    }
}