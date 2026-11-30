using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Types.FIO.FIO2
{
    public enum ModbusFIO2CommandValues : ushort
    {
        LastCommandExecuted = 0,
        LastCommandUnknown = 1,
        LastCommandNACK = 2,
        EndOfCommunication = 8,
    }
}
