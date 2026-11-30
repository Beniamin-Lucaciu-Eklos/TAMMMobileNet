using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.Comm.Modbus.Helpers;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging
{
    public class MiniDLLogRecordAttribute : ModbusAttribute<MiniDLLogRecord>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MINIDL };

        public MiniDLLogRecordAttribute(ushort address, ModbusSlaves slave, MiniDLLoggingTypes loggingType, MiniDLLoggingParameters parameters, IDevice device)
            : base(address, 0, slave, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            LoggingType = loggingType;
            Parameters = parameters;
            RegistryCount = GetRegistryOffset(LoggingType, Parameters);
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLLogRecordAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public static ushort GetRegistryOffset(MiniDLLoggingTypes loggingType, MiniDLLoggingParameters parameters)
        {
            const ushort DateTimeRegistryCount = 3;
            ushort logRegistryCount = DateTimeRegistryCount;

            foreach (MiniDLLogParametersValues parameter in parameters)
            {
                ushort regCount = GetRegistryCount(loggingType, parameter);
                if (regCount == 0)
                    break;

                logRegistryCount += regCount;
            }


            return logRegistryCount;
        }

        private static ushort GetRegistryCount(MiniDLLoggingTypes loggingType, MiniDLLogParametersValues parametersValues)
        {
            switch (parametersValues)
            {
                case MiniDLLogParametersValues.G1:
                case MiniDLLogParametersValues.G2:
                    return (ushort)(loggingType == MiniDLLoggingTypes.MeanValue ? 2 : 8);

                case MiniDLLogParametersValues.Undefined:
                    return 0;

                default:
                    return 2;
            }
        }

        protected override void OnAcquireValue(object value)
        {
            Value = new MiniDLLogRecord();

            byte[] byValue = (byte[])value;

            try
            {
                Value.TimeStamp = ParseHelper.ParseMiniDLTimestamp(byValue);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex, "Fail on acquire log date at:{0}", Address);
                Value.TimeStamp = DateTime.MinValue;
            }

            try
            {
                byte[] parametersData = new byte[byValue.Length - 6];
                Buffer.BlockCopy(byValue, 6, parametersData, 0, byValue.Length - 6);

                AcquireParametersData(parametersData);
            }
            catch (Exception ex)
            {
                throw MiniDLValueParseException.Create(ex.Message, ex);
            }
        }

        private void AcquireParametersData(byte[] parametersData)
        {
            int offset = 0;

            foreach (MiniDLLogParametersValues parameter in Parameters)
            {
                if (parameter == MiniDLLogParametersValues.Undefined)
                    break;

                offset = AcquireParameterData(parameter, parametersData, offset);
            }
        }

        private int AcquireParameterData(MiniDLLogParametersValues parameter, byte[] parametersData, int offset)
        {
            MiniDLLogRecordValueItem valueItem = null;

            switch (parameter)
            {
                case MiniDLLogParametersValues.G1:
                case MiniDLLogParametersValues.G2:
                    valueItem = new MiniDLLogRecordValueItem(parameter, LoggingType, LogValueType.Float);

                    if (LoggingType == MiniDLLoggingTypes.MeanValue)
                    {
                        valueItem.Value = BitConverter.ToSingle(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                        offset += 4;
                    }
                    else
                    {
                        FillParameterStatisticalValues(valueItem, parametersData, offset);
                        offset += 16;
                    }

                    break;

                case MiniDLLogParametersValues.Vme:
                case MiniDLLogParametersValues.TFSmaxG1:
                    valueItem = new MiniDLLogRecordValueItem(parameter, MiniDLLoggingTypes.MeanValue, LogValueType.Float);
                    valueItem.Value = BitConverter.ToSingle(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                    offset += 4;
                    break;

                case MiniDLLogParametersValues.Vm:
                case MiniDLLogParametersValues.Vb:
                case MiniDLLogParametersValues.TFSminG1:
                case MiniDLLogParametersValues.TFSmaxG2:
                case MiniDLLogParametersValues.TFSminG2:
                    valueItem = new MiniDLLogRecordValueItem(parameter, MiniDLLoggingTypes.MeanValue, LogValueType.Int);
                    valueItem.Value = BitConverter.ToInt32(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                    offset += 4;
                    break;

                case MiniDLLogParametersValues.Diagn:
                    valueItem = new MiniDLLogRecordValueItem(parameter, MiniDLLoggingTypes.MeanValue, LogValueType.Diagnostics);
                    valueItem.Value = BitConverter.ToInt32(ExtractParameterMeanValueBytes(parametersData, offset), 0);
                    offset += 4;
                    break;

                default:
                    throw new ArgumentException("Invalid parameter: " + parameter.ToString());
            }

            Value.Values.Add(parameter, valueItem);

            return offset;
        }

        private byte[] ExtractParameterMeanValueBytes(byte[] parametersData, int offset)
        {
            byte[] parameterData = new byte[4];

            Buffer.BlockCopy(parametersData, offset, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);

            return parameterData;
        }

        private void FillParameterStatisticalValues(MiniDLLogRecordValueItem valueItem, byte[] parametersData, int offset)
        {
            byte[] parameterData = new byte[4];

            Buffer.BlockCopy(parametersData, offset, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.MeanValue = BitConverter.ToSingle(parameterData, 0);

            Buffer.BlockCopy(parametersData, offset + 4, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.MaximumValue = BitConverter.ToSingle(parameterData, 0);

            Buffer.BlockCopy(parametersData, offset + 8, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.MinimumValue = BitConverter.ToSingle(parameterData, 0);

            Buffer.BlockCopy(parametersData, offset + 12, parameterData, 0, 4);
            if (BitConverter.IsLittleEndian)
                SwapForBug(parameterData);
            valueItem.StandardDeviation = BitConverter.ToSingle(parameterData, 0);
        }

        private void SwapForBug(byte[] a)
        {
            byte t;

            t = a[0];
            a[0] = a[2];
            a[2] = t;

            t = a[1];
            a[1] = a[3];
            a[3] = t;
        }

        public MiniDLLoggingTypes LoggingType { get; private set; }

        public MiniDLLoggingParameters Parameters { get; private set; }

        public override MiniDLLogRecord Value { get; protected set; }

        public override ModbusRegisterType RegisterType { get { return ModbusRegisterType.LogRecord; } }
    }
}