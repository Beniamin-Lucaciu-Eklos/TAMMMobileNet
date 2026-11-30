using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Communication
{
    public abstract class MiniDLAddressTypeSetAttribute : ModbusAttribute<MiniDLAddressTypes>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLAddressTypeSetAttribute(ushort address, IDevice device)
            : base(address, 1, ModbusSlaves.Slave6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLAddressTypes)value;
        }

        public override MiniDLAddressTypes Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLAddressTypeSet1Attribute : MiniDLAddressTypeSetAttribute
    {
        public MiniDLAddressTypeSet1Attribute(IDevice device)
            : base(241, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLAddressTypeSet1Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.AddressTypeSet1;
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressTypeSet1;
        }
    }

    public class MiniDLAddressTypeSet2Attribute : MiniDLAddressTypeSetAttribute
    {
        public MiniDLAddressTypeSet2Attribute(IDevice device)
            : base(253, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLAddressTypeSet2Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.AddressTypeSet2;
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressTypeSet2;
        }
    }

    public class MiniDLAddressTypeSet3Attribute : MiniDLAddressTypeSetAttribute
    {
        public MiniDLAddressTypeSet3Attribute(IDevice device)
            : base(265, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLAddressTypeSet3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.AddressTypeSet3;
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressTypeSet3;
        }
    }

    public class MiniDLAddressTypeSet4Attribute : MiniDLAddressTypeSetAttribute
    {
        public MiniDLAddressTypeSet4Attribute(IDevice device)
            : base(277, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLAddressTypeSet4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForReading(IDeviceValues valuesForReading)
        {
            return valuesForReading.MiniDL.AddressTypeSet4;
        }

        protected override IDeviceValue<MiniDLAddressTypes> DeviceValueForWriting(IDeviceValues valuesForWriting)
        {
            return valuesForWriting.MiniDL.AddressTypeSet4;
        }
    }
}