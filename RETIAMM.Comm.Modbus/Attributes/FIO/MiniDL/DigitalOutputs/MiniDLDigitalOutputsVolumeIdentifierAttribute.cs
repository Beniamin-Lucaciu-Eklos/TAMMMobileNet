using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.DigitalOutputs
{
    public abstract class MiniDLDigitalOutputVolumeIdentifierBaseAttribute : ModbusAttribute<MiniDLDigitalOutputVolumeIdentifier>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLDigitalOutputVolumeIdentifierBaseAttribute(ushort address, IDevice device)
                : base(address, 1, ModbusSlaves.Slave2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLDigitalOutputVolumeIdentifier)value;
        }

        public override MiniDLDigitalOutputVolumeIdentifier Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLDigitalOutput1VolumeIdentifierAttribute : MiniDLDigitalOutputVolumeIdentifierBaseAttribute
    {
        public MiniDLDigitalOutput1VolumeIdentifierAttribute(IDevice device)
                : base(233, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput1VolumeIdentifierAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput1Settings.VolumeIdentifier;
        }

        protected override IDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput1Settings.VolumeIdentifier;
        }
    }

    public class MiniDLDigitalOutput2VolumeIdentifierAttribute : MiniDLDigitalOutputVolumeIdentifierBaseAttribute
    {
        public MiniDLDigitalOutput2VolumeIdentifierAttribute(IDevice device)
            : base(242, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLDigitalOutput2VolumeIdentifierAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.DigitalOutput2Settings.VolumeIdentifier;
        }

        protected override IDeviceValue<MiniDLDigitalOutputVolumeIdentifier> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.DigitalOutput2Settings.VolumeIdentifier;
        }
    }
}