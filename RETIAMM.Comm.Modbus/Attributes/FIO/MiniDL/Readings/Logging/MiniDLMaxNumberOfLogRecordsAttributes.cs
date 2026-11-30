using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLMaxNumberOfLogRecordsBaseAttribute : ModbusUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLMaxNumberOfLogRecordsBaseAttribute(ModbusSlaves slave, IDevice device)
            : base(217, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            IDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.MaxNumberOfRecords = Value;
            settings.SetValueExceptionIfNeeded(ValueException);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave).Value.MaxNumberOfRecords);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            IDeviceValue<MiniDLSlaveLoggingSettings> writingSettings = valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave);
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).SetValue(writingSettings.Value, writingSettings.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave).Invalidate();
        }
    }

    public class MiniDLMaxNumberOfRecordsLogSlave3Attribute : MiniDLMaxNumberOfLogRecordsBaseAttribute
    {
        public MiniDLMaxNumberOfRecordsLogSlave3Attribute(IDevice device)
            : base(ModbusSlaves.Slave3, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLMaxNumberOfRecordsLogSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLMaxNumberOfRecordsLogSlave4Attribute : MiniDLMaxNumberOfLogRecordsBaseAttribute
    {
        public MiniDLMaxNumberOfRecordsLogSlave4Attribute(IDevice device)
            : base(ModbusSlaves.Slave4, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLMaxNumberOfRecordsLogSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLMaxNumberOfRecordsLogSlave5Attribute : MiniDLMaxNumberOfLogRecordsBaseAttribute
    {
        public MiniDLMaxNumberOfRecordsLogSlave5Attribute(IDevice device)
            : base(ModbusSlaves.Slave5, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLMaxNumberOfRecordsLogSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}