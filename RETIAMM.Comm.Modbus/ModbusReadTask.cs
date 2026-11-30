using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Types;

namespace RETIAMM.Comm.Modbus
{
    internal class ModbusReadTask : TaskBase<ModbusFieldBase[]>
    {
        private IDevice _device;
        private ModBus.Connection _connection;
        private ModbusFieldBase[] _attributes;

        public ModbusReadTask(IDevice device, ModBus.Connection connection, ModbusFieldBase[] attributes)
        {
            _device = device;
            _connection = connection;
            _attributes = attributes;
        }

        protected override void OnStartTask(IAsyncResult<ModbusFieldBase[]> asyncResult)
        {
            Stopwatch swRead = new Stopwatch();
            try
            {
                Action<ModbusFieldBase, object> logActivity = (attribute, value) =>
                {
                    TULogger.WriteInfo("Read:{0} - value:{1}", attribute.ToString(),
                                        value.ValueToString(attribute.ValueType == typeof(string)));
                };

                if (_device.Model.Name == DeviceModelNames.FIORENTINI_EXPLORER_MINIDL
                    || _device.Model.Name == DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD)
                    ProcessMiniDLAttributes(swRead);
                else
                    throw new NotImplementedException("Unmanaged Modbus Device " + _device.Model.Name.ToString());

                asyncResult.SetAsCompleted(_attributes, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
            finally
            {
                swRead.Stop();
            }
        }

        private void ProcessMiniDLAttributes(Stopwatch swRead)
        {
            foreach (ModbusFieldBase attribute in _attributes)
            {
                swRead.Restart();

                switch (attribute.RegisterType)
                {
                    case ModbusRegisterType.Char:
                        byte[] readChars = _connection.Read(attribute.Address, attribute.RegistryCount);
                        LogReadTime(attribute, "Char", swRead.ElapsedMilliseconds);

                        for (int i = 0; i < attribute.RegistryCount; i += 2)
                        {
                            byte swap = readChars[i];
                            readChars[i] = readChars[i + 1];
                            readChars[i + 1] = swap;
                        }

                        int contentLength;
                        for (contentLength = 0; contentLength < attribute.RegistryCount && readChars[contentLength] != 0; ++contentLength) ;

                        if (contentLength != attribute.RegistryCount)
                        {
                            byte[] byContent = new byte[contentLength];
                            System.Buffer.BlockCopy(readChars, 0, byContent, 0, contentLength);
                            readChars = byContent;
                        }

                        LogActivity(attribute, readChars);

                        attribute.AcquireValue(readChars);
                        break;

                    case ModbusRegisterType.ByteArray:
                        byte[] byRead = _connection.Read(attribute.Address, (ushort)(attribute.RegistryCount * 2));

                        LogReadTime(attribute, "ByteArray", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, byRead);

                        attribute.AcquireValue(byRead);
                        break;

                    case ModbusRegisterType.Uint:
                    case ModbusRegisterType.Hour:
                        ModBus.Register.UInt regUInt = new ModBus.Register.UInt(attribute.Address);

                        ushort readIntValue = regUInt.Read(_connection);

                        LogReadTime(attribute, "UInt", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, readIntValue);

                        attribute.AcquireValue(readIntValue);
                        break;

                    case ModbusRegisterType.Int:
                        ModBus.Register.Int regInt = new ModBus.Register.Int(attribute.Address);
                        short readShortValue = regInt.Read(_connection);

                        LogReadTime(attribute, "Int", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, readShortValue);

                        attribute.AcquireValue(readShortValue);
                        break;

                    case ModbusRegisterType.Long:
                        ModBus.Register.Long regLong = new ModBus.Register.Long(attribute.Address);
                        int readLongValue = regLong.Read(_connection);

                        LogReadTime(attribute, "Long", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, readLongValue);

                        attribute.AcquireValue(readLongValue);
                        break;

                    case ModbusRegisterType.ULong:
                        ModBus.Register.ULong regULong = new ModBus.Register.ULong(attribute.Address);
                        ulong uLongValue = regULong.Read(_connection);

                        LogReadTime(attribute, "ULong", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, uLongValue);

                        attribute.AcquireValue(uLongValue);
                        break;

                    case ModbusRegisterType.Float:
                        ModBus.Register.Float regFloat = new ModBus.Register.Float(attribute.Address);
                        float readFloatValue = regFloat.Read(_connection);

                        LogReadTime(attribute, "Float", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, readFloatValue);

                        attribute.AcquireValue(readFloatValue);
                        break;

                    case ModbusRegisterType.DateTime:
                        object[] odt = ReadDate(attribute.Address, attribute.RegistryCount);

                        LogActivity(attribute, odt);

                        attribute.AcquireValue(odt);
                        break;

                    case ModbusRegisterType.Time:
                        ushort address = attribute.Address;
                        ModBus.Register.UInt regWU = new ModBus.Register.UInt(address);

                        object[] mwup = new object[2];
                        mwup[0] = regWU.Read(_connection);

                        LogReadTime(attribute, "UInt", swRead.ElapsedMilliseconds);

                        address++;
                        regWU = new ModBus.Register.UInt(address);
                        swRead.Restart();
                        mwup[1] = regWU.Read(_connection);

                        LogReadTime(attribute, "Time", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, mwup);

                        attribute.AcquireValue(mwup);
                        break;

                    case ModbusRegisterType.Sensor1Alarm:
                        object[] os1al = ReadSensorAlarm(attribute.Address, attribute.RegistryCount, MiniDLAlarmId.G1);
                        attribute.AcquireValue(os1al);
                        break;

                    case ModbusRegisterType.Sensor2Alarm:
                        object[] os2al = ReadSensorAlarm(attribute.Address, attribute.RegistryCount, MiniDLAlarmId.G2);
                        attribute.AcquireValue(os2al);
                        break;

                    case ModbusRegisterType.Unicode:
                        byte[] byUnicode = _connection.Read(attribute.Address, attribute.RegistryCount);

                        LogReadTime(attribute, "Unicode", swRead.ElapsedMilliseconds);

                        SwapChars(byUnicode);

                        LogActivity(attribute, byUnicode);

                        attribute.AcquireValue(byUnicode);
                        break;

                    case ModbusRegisterType.LogRecord:
                    case ModbusRegisterType.AlarmRecord:
                    case ModbusRegisterType.EventRecord:
                        object record = ReadLogRecord(attribute.Address, (ushort)(attribute.RegistryCount));

                        LogReadTime(attribute, "LogRecord", swRead.ElapsedMilliseconds);
                        LogActivity(attribute, record);

                        attribute.AcquireValue(record);
                        break;

                    default:
                        throw new InvalidOperationException("Invalid RegisterType " + attribute.RegisterType.ToString());
                }
            }
        }

        private object[] ReadDate(ushort startAddress, ushort length)
        {
            object[] objRet = { 0, 0, 0, 0, 0, 0 };
            ModBus.Register.UInt mbReg;
            ushort address = startAddress;

            Stopwatch swRead = new Stopwatch();
            try
            {
                for (int i = 0; i < length; i++)
                {
                    mbReg = new ModBus.Register.UInt(address);
                    address++;
                    swRead.Restart();
                    objRet[i] = mbReg.Read(_connection);
                    LogReadTime(address, 1, "UInt", swRead.ElapsedMilliseconds);
                }
            }
            finally
            {
                swRead.Stop();
            }

            return objRet;
        }

        private object ReadLogRecord(ushort startAddress, ushort count)
        {
            object objRet = _connection.Read(startAddress, (ushort)(count * 2));
            return objRet;
        }

        private object[] ReadSensorAlarm(ushort startAddress, ushort length, MiniDLAlarmId SensorId)
        {
            ushort address = startAddress;
            ushort stepReg = length;
            ModBus.Register.UInt mbrEventMask;
            ModBus.Register.UInt mbrAlarmMask;

            bool bFound = false;

            object[] objRet = { 0, 0.0, 0.0, 0.0, 0.0, 0.0, 0.0, 0, 0 };

            Stopwatch swRead = new Stopwatch();
            try
            {
                while ((!bFound) && (address <= 440))
                {
                    ModBus.Register.UInt mbrSignId = new ModBus.Register.UInt(address);

                    swRead.Restart();
                    uint sid = mbrSignId.Read(_connection);
                    LogReadTime(address, 1, "Sensor", swRead.ElapsedMilliseconds);

                    if (sid == (uint)SensorId)
                    {
                        objRet[0] = sid;
                        objRet[1] = ReadFloatReg((ushort)(address + 1), _connection);
                        objRet[2] = ReadFloatReg((ushort)(address + 3), _connection);
                        objRet[3] = ReadFloatReg((ushort)(address + 5), _connection);
                        objRet[4] = ReadFloatReg((ushort)(address + 7), _connection);
                        objRet[5] = ReadFloatReg((ushort)(address + 9), _connection);
                        objRet[6] = ReadFloatReg((ushort)(address + 11), _connection);

                        mbrEventMask = new ModBus.Register.UInt((ushort)(address + 15));
                        mbrAlarmMask = new ModBus.Register.UInt((ushort)(address + 16));

                        swRead.Restart();
                        objRet[7] = mbrEventMask.Read(_connection);
                        LogReadTime(mbrEventMask.Address, 1, "Sensor", swRead.ElapsedMilliseconds);

                        swRead.Restart();
                        objRet[8] = mbrAlarmMask.Read(_connection);
                        LogReadTime(mbrAlarmMask.Address, 1, "Sensor", swRead.ElapsedMilliseconds);

                        bFound = true;
                    }

                    address = (ushort)(address + stepReg);
                }
            }
            finally
            {
                swRead.Stop();
            }

            return objRet;
        }

        private float ReadFloatReg(ushort address, ModBus.Connection mbc)
        {
            Stopwatch swRead = new Stopwatch();
            try
            {
                ModBus.Register.Float mbrRegS = new ModBus.Register.Float(address);
                float resVal = mbrRegS.Read(mbc);
                LogReadTime(address, 1, "Float", swRead.ElapsedMilliseconds);
                return resVal;
            }
            finally
            {
                swRead.Stop();
            }
        }

        private void SwapChars(byte[] arSwap)
        {
            for (int i = 0; i < arSwap.Length; i += 2)
            {
                byte swap = arSwap[i];
                arSwap[i] = arSwap[i + 1];
                arSwap[i + 1] = swap;
            }
        }

        private void LogReadTime(ModbusFieldBase attribute, string type, long milliseconds)
        {
            LogReadTime(attribute.Address, attribute.RegistryCount, type, milliseconds);
        }

        private void LogReadTime(ushort address, ushort count, string type, long milliseconds)
        {
            if (RETIAMMDebug.DEBUG_LOG_MINIDL_READINGS)
                TULogger.WriteInfo("Read Registry: {0}, Count: {1}, type: {2}, in {3} milliseconds", address, count, type, milliseconds);
        }

        private void LogActivity(ModbusFieldBase attribute, object value)
        {
            TULogger.WriteInfo("Read:{0} - value:{1}", attribute.ToString(),
                                value.ValueToString(attribute.ValueType == typeof(string)));
        }

        protected override ModbusFieldBase[] DefaultResult { get { return _attributes; } }
    }
}