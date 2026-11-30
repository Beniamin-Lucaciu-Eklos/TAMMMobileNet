using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Ctr.Methods.Tecnosystem
{
    public class TecnosystemPitagoraBatteryChangeMethod : BatteryChangeMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE_TECNOSYSTEM_PITAGORA }; 

        protected const CTRObj ObjId = CTRObj.SostituzioneBatterie;

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TecnosystemPitagoraBatteryChangeMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public TecnosystemPitagoraBatteryChangeMethod(IDevice device)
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
                return 1;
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
