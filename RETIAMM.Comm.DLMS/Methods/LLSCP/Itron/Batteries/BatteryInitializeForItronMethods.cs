using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Methods.LLSCP.Itron.Batteries
{
    public abstract class BatteryInitializeBaseForItronMethod : DLMSMethod<ushort>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BATTERY_CHANGE };
        private const ushort ScriptID = 1;

        public BatteryInitializeBaseForItronMethod(byte[] obis, int classId, int id, IDevice device)
                : base(obis, classId, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(ScriptID);
        }

        public override DLMS.TypedValue TypedValue { get { return DLMS.TypedValue.CreateSimple(Value); } }
    }

    public class Battery0InitializeForItronMethod : BatteryInitializeBaseForItronMethod
    {   
        public Battery0InitializeForItronMethod(IDevice device)
                : base(new byte[] { 0, 1, 10, 0, 130, 255 }, 9, 1, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery0InitializeForItronMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class Battery1InitializeForItronMethod : BatteryInitializeBaseForItronMethod
    {
        public Battery1InitializeForItronMethod(IDevice device)
                : base(new byte[] { 0, 0, 10, 0, 130, 255 }, 9, 1, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(Battery1InitializeForItronMethod), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}