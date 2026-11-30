using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public abstract class MiniDLLoggingStrategiesAttribute : ModbusNumericAttribute<MiniDLLoggingStrategies>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLoggingStrategiesAttribute(ModbusSlaves slave, IDevice device)
            : base(216, 1, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcquireValue(object value)
        {
            Value = (MiniDLLoggingStrategies)Convert.ToUInt16(value, CultureInfo.InvariantCulture);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave).Value.Strategy);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            IDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.Strategy = Value;
            settings.SetValueExceptionIfNeeded(ValueException);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            IDeviceValue<MiniDLSlaveLoggingSettings> writingSettings = valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave);
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).SetValue(writingSettings.Value, writingSettings.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).Invalidate(exInvalidate);
        }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.Uint; } }
    }

    public class MiniDLLoggingStrategiesSlave3Attribute : MiniDLLoggingStrategiesAttribute
    {
        public MiniDLLoggingStrategiesSlave3Attribute(IDevice device)
            : base(ModbusSlaves.Slave3, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingStrategiesSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStrategiesSlave4Attribute : MiniDLLoggingStrategiesAttribute
    {
        public MiniDLLoggingStrategiesSlave4Attribute(IDevice device)
            : base(ModbusSlaves.Slave4, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingStrategiesSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingStrategiesSlave5Attribute : MiniDLLoggingStrategiesAttribute
    {
        public MiniDLLoggingStrategiesSlave5Attribute(IDevice device)
            : base(ModbusSlaves.Slave5, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingStrategiesSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}