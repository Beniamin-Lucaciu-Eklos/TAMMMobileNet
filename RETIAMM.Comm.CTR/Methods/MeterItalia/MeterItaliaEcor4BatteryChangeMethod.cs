using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Ctr.Methods.MeterItalia
{
    public class MeterItaliaEcor4BatteryChangeMethod : BatteryChangeMethod
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE_METERITALIA_ECOR4 };

        protected const CTRObj ObjId = CTRObj.SostituzioneBatterie;

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MeterItaliaEcor4BatteryChangeMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public MeterItaliaEcor4BatteryChangeMethod(IDevice device)
            : base(ObjId, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new BatteryChangeSettings();
        }

        protected override int M1Number
        {
            get
            {
                return 2;
            }
        }

        protected override int M1Type
        {
            get
            {
                return 6;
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
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        protected override int M4Type
        {
            get
            {
                return BATTERY_NOT_IMPLEMENTED;
            }
        }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            BatteryChangeSettings newValue = new BatteryChangeSettings();
            newValue.Add(Batteries.M1, new BatteryInfo(true));
            SetValue(newValue);
        }
    }
}
