using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputModeBaseAttribute : ModbusAttribute<MiniDLDigitalOutputMode>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputModeBaseAttribute(ushort address, IDevice device)
            : base(address, 1, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputMode)value;
        }

        public override MiniDLDigitalOutputMode Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1ModeAttribute : MiniDLDigitalOutputModeBaseAttribute
    {
        public MiniDLDigitalOutput1ModeAttribute(IDevice device)
            : base(231, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput1ModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputMode> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.Mode;
        }

        protected override IDeviceValue<MiniDLDigitalOutputMode> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.Mode;
        }
    }

    public class MiniDLDigitalOutput2ModeAttribute : MiniDLDigitalOutputModeBaseAttribute
    {
        public MiniDLDigitalOutput2ModeAttribute(IDevice device)
            : base(240, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput2ModeAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputMode> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.Mode;
        }

        protected override IDeviceValue<MiniDLDigitalOutputMode> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.Mode;
        }
    }
}