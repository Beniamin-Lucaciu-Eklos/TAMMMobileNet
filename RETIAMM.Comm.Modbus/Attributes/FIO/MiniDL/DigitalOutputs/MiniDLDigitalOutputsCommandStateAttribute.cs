using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputCommandStateBaseAttribute : ModbusAttribute<MiniDLDigitalOutputCommandState>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputCommandStateBaseAttribute(ushort address, IDevice device)
                : base(address, 1, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputCommandState)value;
        }

        public override MiniDLDigitalOutputCommandState Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1CommandStateAttribute : MiniDLDigitalOutputCommandStateBaseAttribute
    {
        public MiniDLDigitalOutput1CommandStateAttribute(IDevice device)
            : base(234, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput1CommandStateAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.CommandState;
        }

        protected override IDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.CommandState;
        }
    }

    public class MiniDLDigitalOutput2CommandStateAttribute : MiniDLDigitalOutputCommandStateBaseAttribute
    {
        public MiniDLDigitalOutput2CommandStateAttribute(IDevice device)
            : base(243, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput2CommandStateAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.CommandState;
        }

        protected override IDeviceValue<MiniDLDigitalOutputCommandState> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.CommandState;
        }
    }
}