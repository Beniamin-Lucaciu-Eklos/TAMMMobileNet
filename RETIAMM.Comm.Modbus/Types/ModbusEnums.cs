using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;

namespace RETIAMM.Comm.Modbus.Types
{
    public enum ModbusRegisterType
    {
        Char,
        Uint,
        Int,
        Float,
        Long,
        ULong,
        DateTime,
        Time,
        Sensor1Alarm,
        Sensor2Alarm,
        Unicode,
        Hour,
        LogRecord,
        AlarmRecord,
        EventRecord,
        ByteArray,
        CommandWithResult,
    }
}