using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public abstract class MiniDLLoggingStatusSlaveAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLoggingStatusSlaveAttribute(ModbusSlaves slave, IDevice device)
            : base(202, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            IDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.IsActive = Value == 1;
            settings.SetValueExceptionIfNeeded(ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).Invalidate(exInvalidate);
        }
    }

    public class MiniDLLoggingStatusSlave3Attribute : MiniDLLoggingStatusSlaveAttribute
    {
        public MiniDLLoggingStatusSlave3Attribute(IDevice device)
            : base(ModbusSlaves.Slave3, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingStatusSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStatusSlave4Attribute : MiniDLLoggingStatusSlaveAttribute
    {
        public MiniDLLoggingStatusSlave4Attribute(IDevice device)
            : base(ModbusSlaves.Slave4, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingStatusSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStatusSlave5Attribute : MiniDLLoggingStatusSlaveAttribute
    {
        public MiniDLLoggingStatusSlave5Attribute(IDevice device)
            : base(ModbusSlaves.Slave5, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingStatusSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}