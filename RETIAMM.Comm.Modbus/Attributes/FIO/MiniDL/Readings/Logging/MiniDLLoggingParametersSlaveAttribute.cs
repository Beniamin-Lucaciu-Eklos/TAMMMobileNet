using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLLoggingParametersSlaveAttribute : ModbusAttribute<IModbusByteArray>, IModbusByteArray
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLoggingParametersSlaveAttribute(ModbusSlaves slave, IDevice device)
            : this(219, 10, slave, device)
        {
        }

        public MiniDLLoggingParametersSlaveAttribute(ushort address, ushort count, ModbusSlaves slave, IDevice device)
            : base(address, count, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Parameters = new MiniDLLoggingParameters();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingParametersSlaveAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] byValue = (byte[])value;

            Parameters.Parameter1 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 0);
            Parameters.Parameter2 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 2);
            Parameters.Parameter3 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 4);
            Parameters.Parameter4 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 6);
            Parameters.Parameter5 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 8);
            Parameters.Parameter6 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 10);
            Parameters.Parameter7 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 12);
            Parameters.Parameter8 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 14);
            Parameters.Parameter9 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 16);
            Parameters.Parameter10 = (MiniDLLogParametersValues)BitConverter.ToInt16(byValue, 18);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            Parameters.GetValuesFrom(valuesForWriting.MiniDL.SlaveLoggingSettingsEnsured(Slave).Value.Parameters);
            SetValue((IModbusByteArray)this);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            IDeviceValue<MiniDLSlaveLoggingSettings> settings = valuesForReading.MiniDL.SlaveLoggingSettingsEnsured(Slave);

            settings.Value.Parameters.GetValuesFrom(Parameters);
            settings.SetValueExceptionIfNeeded(ValueException);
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

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.ByteArray; } }

        public override IModbusByteArray Value
        {
            get { return this; }
            protected set { /* intentionally empty */ }
        }

        public MiniDLLoggingParameters Parameters { get; private set; }

        public byte[] GetBytes()
        {
            List<byte> bytes = new List<byte>();

            foreach (var parameter in Parameters)
            {
                byte[] byParamValue;

                ushort paramValue = (ushort)parameter;
                if (paramValue != 0)
                    byParamValue = BitConverter.GetBytes(paramValue);
                else
                    byParamValue = new byte[2];

                bytes.AddRange(byParamValue);
            }

            return bytes.ToArray();
        }
    }

    public class MiniDLLoggingParametersSlave3Attribute : MiniDLLoggingParametersSlaveAttribute
    {
        public MiniDLLoggingParametersSlave3Attribute(IDevice device)
            : base(ModbusSlaves.Slave3, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingParametersSlave3Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingParametersSlave4Attribute : MiniDLLoggingParametersSlaveAttribute
    {
        public MiniDLLoggingParametersSlave4Attribute(IDevice device)
            : base(ModbusSlaves.Slave4, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingParametersSlave4Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }

    public class MiniDLLoggingParametersSlave5Attribute : MiniDLLoggingParametersSlaveAttribute
    {
        public MiniDLLoggingParametersSlave5Attribute(IDevice device)
            : base(ModbusSlaves.Slave5, device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLoggingParametersSlave5Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}