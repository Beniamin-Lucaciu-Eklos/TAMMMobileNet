
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using TSM;
using RETIAMM.Contracts.Devices;
using System.Collections;
using RETIAMM.Comm.Modbus.Types;
using RETIAMM.Comm.Modbus.Types.FIO;
using System.Globalization;

namespace RETIAMM.Comm.Modbus
{
    internal class ModbusWriteTask : TaskBase<ModbusFieldBase[]>
    {
        private IDevice _device;
        private ModBus.Connection _connection;
        private ModbusFieldBase[] _attributes;

        public ModbusWriteTask(IDevice device, ModBus.Connection connection, params ModbusFieldBase[] attributes)
        {
            _device = device;
            _connection = connection;
            _attributes = attributes;
        }

        protected override void OnStartTask(IAsyncResult<ModbusFieldBase[]> asyncResult)
        {
            try
            {
                if (_device.Model.Name == DeviceModelNames.FIORENTINI_EXPLORER_MINIDL
                    || _device.Model.Name == DeviceModelNames.FIORENTINI_EXPLORER_MINIEVCD)
                    ProcessMiniDLAttributes();
                else
                    throw new NotImplementedException("Unmanaged Modbus Device " + _device.Model.Name.ToString());

                asyncResult.SetAsCompleted(_attributes, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private void ProcessMiniDLAttributes()
        {
            foreach (var attribute in _attributes)
            {
                try
                {
                    switch (attribute.RegisterType)
                    {
                        case ModbusRegisterType.Char:
                            {
                                string textValue = (string)attribute.Value;
                                textValue = (textValue == null ? string.Empty : textValue);
                                byte[] byTextValue = Encoding.ASCII.GetBytes(textValue);
                                byte[] byToWrite = new byte[attribute.RegistryCount];
                                System.Buffer.BlockCopy(byTextValue, 0, byToWrite, 0, byTextValue.Length);
                                for (int i = 0; i < attribute.RegistryCount; i += 2)
                                {
                                    byte swap = byToWrite[i];
                                    byToWrite[i] = byToWrite[i + 1];
                                    byToWrite[i + 1] = swap;
                                }

                                _connection.Write(attribute.Address, byToWrite);
                                LogActivity(attribute, byToWrite);
                                break;
                            }

                        case ModbusRegisterType.Uint:
                            ModBus.Register.UInt regUInt = new ModBus.Register.UInt(attribute.Address);
                            ushort uintValue = Convert.ToUInt16(attribute.Value);
                            regUInt.Write(_connection, uintValue);
                            LogActivity(attribute, uintValue);
                            break;

                        case ModbusRegisterType.Long:
                            ModBus.Register.Long regLong = new ModBus.Register.Long(attribute.Address);
                            regLong.Write(_connection, (int)attribute.Value);
                            LogActivity(attribute, attribute.Value);
                            break;

                        case ModbusRegisterType.ULong:
                            ModBus.Register.Long regULong = new ModBus.Register.Long(attribute.Address);
                            regULong.Write(_connection, (int)attribute.Value);
                            LogActivity(attribute, attribute.Value);
                            break;

                        case ModbusRegisterType.Float:
                            WriteFloatReg(attribute.Address, _connection, (float)attribute.Value);
                            LogActivity(attribute, attribute.Value);
                            break;

                        case ModbusRegisterType.DateTime:
                            WriteDate(attribute);
                            break;

                        case ModbusRegisterType.Time:
                            WriteModemWakeUp(attribute);
                            LogActivity(attribute, attribute.Value);
                            break;

                        case ModbusRegisterType.Sensor1Alarm:
                            WriteSensorAlarm(attribute.Address, attribute.RegistryCount, attribute.Value, MiniDLAlarmId.G1);
                            LogActivity(attribute, attribute.Value);
                            break;

                        case ModbusRegisterType.Sensor2Alarm:
                            WriteSensorAlarm(attribute.Address, attribute.RegistryCount, attribute.Value, MiniDLAlarmId.G2);
                            LogActivity(attribute, attribute.Value);
                            break;

                        case ModbusRegisterType.Unicode:
                            byte[] byUni = Encoding.Unicode.GetBytes((string)attribute.Value);
                            _connection.Write(attribute.Address, SwapChars(byUni));
                            LogActivity(attribute, attribute.Value);
                            break;

                        case ModbusRegisterType.Hour:
                            ModBus.Register.UInt regHH = new ModBus.Register.UInt(attribute.Address);
                            TimeSpan ts = (TimeSpan)attribute.Value;
                            ushort vhh = Convert.ToUInt16(ts.Hours);
                            regHH.Write(_connection, vhh);
                            LogActivity(attribute, vhh);
                            break;

                        case ModbusRegisterType.ByteArray:
                            {
                                byte[] byToWrite = ((IModbusByteArray)attribute.Value).GetBytes();
                                _connection.Write(attribute.Address, byToWrite);
                                LogActivity(attribute, byToWrite);
                                break;
                            }

                        case ModbusRegisterType.CommandWithResult:
                            ushort valueToWrite = Convert.ToUInt16(attribute.Value, CultureInfo.InvariantCulture);
                            ModBus.Register.UInt regCmd = new ModBus.Register.UInt(attribute.Address);
                            regCmd.Write(_connection, valueToWrite);
                            Thread.Sleep(2000);
                            ushort commandResult = 0xffff;
                            try
                            {
                                commandResult = regCmd.Read(_connection);
                                TULogger.WriteInfo("Successfully written Command:{0} - value:{1} - Result from device:{2}",
                                                attribute.ToString(), valueToWrite, commandResult);
                            }
                            catch
                            {
                                TULogger.WriteInfo("ERROR - Successfully written Command:{0} - value:{1} but unable to read the result from device",
                                                attribute.ToString(), valueToWrite);
                                throw;
                            }

                            attribute.AcquireValue(commandResult);
                            ((IModbusFIOCommandResultEvaluator)attribute).CheckResult();
                            break;

                        default:
                            throw new InvalidOperationException("Invalid RegisterType " + attribute.RegisterType.ToString());
                    }
                }
                catch (Exception ex)
                {
                    attribute.AcquireValue(ex);
                    TULogger.WriteError("Unexpected error when writing:{0} - value:{1} - error{2}", attribute.ToString(), attribute.Value.ValueToString(attribute.ValueType == typeof(string)), ex.Message);
                }
            }
        }

        private void WriteSensorAlarm(ushort regAdr, ushort arLen, object value, MiniDLAlarmId signalId)
        {
            MiniDLAlarmThresholds sAlarmSet = (MiniDLAlarmThresholds)value;

            ushort startAddress = regAdr;
            ushort startAddressWrite = regAdr;
            ModBus.Register.UInt mbrEventMask;
            ModBus.Register.UInt mbrAlarmMask;

            ushort stepReg = arLen;
            bool bFound = false;
            uint sid;

            ModBus.Register.UInt mbrSignId;

            while ((!bFound) && (startAddress <= 440))
            {

                mbrSignId = new ModBus.Register.UInt(startAddress);
                sid = mbrSignId.Read(_connection);

                if (sid == (uint)signalId)
                {
                    startAddressWrite = startAddress;
                    bFound = true;
                }

                startAddress = (ushort)(startAddress + stepReg);
            }

            if (bFound)
            {
                WriteFloatReg((ushort)(startAddressWrite + 1), _connection, sAlarmSet.FaultHigh.ThresholdValue);
                WriteFloatReg((ushort)(startAddressWrite + 3), _connection, sAlarmSet.AlarmHighHigh.ThresholdValue);
                WriteFloatReg((ushort)(startAddressWrite + 5), _connection, sAlarmSet.AlarmHigh.ThresholdValue);
                WriteFloatReg((ushort)(startAddressWrite + 7), _connection, sAlarmSet.AlarmLow.ThresholdValue);
                WriteFloatReg((ushort)(startAddressWrite + 9), _connection, sAlarmSet.AlarmLowLow.ThresholdValue);
                WriteFloatReg((ushort)(startAddressWrite + 11), _connection, sAlarmSet.FaultLow.ThresholdValue);

                mbrEventMask = new ModBus.Register.UInt((ushort)(startAddressWrite + 15));
                mbrAlarmMask = new ModBus.Register.UInt((ushort)(startAddressWrite + 16));

                WriteSensorMask(sAlarmSet, mbrEventMask, mbrAlarmMask);

            }
            else
            {
                startAddress = regAdr;
                bFound = false;

                while ((!bFound) && (startAddress <= 440))
                {
                    mbrSignId = new ModBus.Register.UInt(startAddress);
                    sid = mbrSignId.Read(_connection);

                    if (sid == (uint)MiniDLAlarmId.NotSet)
                    {
                        mbrSignId.Write(_connection, (ushort)signalId);
                        WriteFloatReg((ushort)(startAddress + 1), _connection, sAlarmSet.FaultHigh.ThresholdValue);
                        WriteFloatReg((ushort)(startAddress + 3), _connection, sAlarmSet.AlarmHighHigh.ThresholdValue);
                        WriteFloatReg((ushort)(startAddress + 5), _connection, sAlarmSet.AlarmHigh.ThresholdValue);
                        WriteFloatReg((ushort)(startAddress + 7), _connection, sAlarmSet.AlarmLow.ThresholdValue);
                        WriteFloatReg((ushort)(startAddress + 9), _connection, sAlarmSet.AlarmLowLow.ThresholdValue);
                        WriteFloatReg((ushort)(startAddress + 11), _connection, sAlarmSet.FaultLow.ThresholdValue);

                        mbrEventMask = new ModBus.Register.UInt((ushort)(startAddress + 15));
                        mbrAlarmMask = new ModBus.Register.UInt((ushort)(startAddress + 16));

                        WriteSensorMask(sAlarmSet, mbrEventMask, mbrAlarmMask);

                        bFound = true;
                    }

                    startAddress = (ushort)(startAddress + stepReg);
                }
            }
        }

        private void WriteSensorMask(MiniDLAlarmThresholds sAlarmSet, ModBus.Register.UInt mbrEventMask, ModBus.Register.UInt mbrAlarmMask)
        {

            BitArray bitAlarm = new BitArray(16);
            BitArray bitEvent = new BitArray(16);

            bitAlarm[0] = sAlarmSet.FaultLow.AlarmEnabled;
            bitEvent[0] = sAlarmSet.FaultLow.EventEnabled;
            bitAlarm[1] = sAlarmSet.AlarmLowLow.AlarmEnabled;
            bitEvent[1] = sAlarmSet.AlarmLowLow.EventEnabled;
            bitAlarm[2] = sAlarmSet.AlarmLow.AlarmEnabled;
            bitEvent[2] = sAlarmSet.AlarmLow.EventEnabled;
            bitAlarm[3] = sAlarmSet.AlarmHigh.AlarmEnabled;
            bitEvent[3] = sAlarmSet.AlarmHigh.EventEnabled;
            bitAlarm[4] = sAlarmSet.AlarmHighHigh.AlarmEnabled;
            bitEvent[4] = sAlarmSet.AlarmHighHigh.EventEnabled;
            bitAlarm[5] = sAlarmSet.FaultHigh.AlarmEnabled;
            bitEvent[5] = sAlarmSet.FaultHigh.EventEnabled;

            //Array TMP = new Array[16];
            //bitEvent.CopyTo(TMP , 0);
            //Array.Reverse(TMP);
            //TMP.CopyTo(bitEvent, 0);

            byte[] bAlarm = new byte[2];
            byte[] bEvent = new byte[2];

            bitAlarm.CopyTo(bAlarm, 0);
            bitEvent.CopyTo(bEvent, 0);

            ushort _iAlarm = BitConverter.ToUInt16(bAlarm, 0);
            ushort _iEvent = BitConverter.ToUInt16(bEvent, 0);

            mbrAlarmMask.Write(_connection, _iAlarm);
            mbrEventMask.Write(_connection, _iEvent);

        }

        private void WriteFloatReg(ushort nReg, ModBus.Connection mbc, float val)
        {
            ModBus.Register.Float mbrRegS = new ModBus.Register.Float(nReg);
            mbrRegS.Write(mbc, val);
        }

        private void WriteModemWakeUp(ModbusFieldBase attribute)
        {
            TimeSpan tsWakeUp = (TimeSpan)attribute.Value;
            ModBus.Register.UInt regUint;
            ushort address = attribute.Address;

            regUint = new ModBus.Register.UInt(address);
            regUint.Write(_connection, (ushort)tsWakeUp.Hours);
            address++;
            regUint = new ModBus.Register.UInt(address);
            regUint.Write(_connection, (ushort)tsWakeUp.Minutes);
        }

        private void WriteDate(ModbusFieldBase attribute)
        {
            ushort[] dateAsUshort = { 0, 0, 0, 0, 0, 0, 7 };

            DateTime dtWrt = Convert.ToDateTime(attribute.Value);
            dateAsUshort[0] = (ushort)dtWrt.Year;
            dateAsUshort[1] = (ushort)dtWrt.Month;
            dateAsUshort[2] = (ushort)dtWrt.Day;
            dateAsUshort[3] = (ushort)dtWrt.Hour;
            dateAsUshort[4] = (ushort)dtWrt.Minute;
            dateAsUshort[5] = (ushort)dtWrt.Second;

            ModBus.Register.UInt mbReg;

            ushort address = attribute.Address;

            for (int i = 0; i <= attribute.RegistryCount; i++)
            {
                mbReg = new ModBus.Register.UInt(address);
                address++;

                mbReg.Write(_connection, dateAsUshort[i]);
            }

            LogActivity(attribute, dateAsUshort);
        }

        private byte[] SwapChars(byte[] arSwap)
        {
            for (int i = 0; i < arSwap.Length; i += 2)
            {
                byte swap = arSwap[i];
                arSwap[i] = arSwap[i + 1];
                arSwap[i + 1] = swap;
            }
            return arSwap;
        }

        private void LogActivity(ModbusFieldBase attribute, object value)
        {
            TULogger.WriteInfo("Successfully written:{0} - value:{1}", attribute.ToString(),
                                value.ValueToString(attribute.ValueType == typeof(string)));
        }

        protected override ModbusFieldBase[] DefaultResult { get { return _attributes; } }
    }
}
