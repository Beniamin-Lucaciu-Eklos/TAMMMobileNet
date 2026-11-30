using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Types.FIO.MiniDL
{
    public class MiniDLFlowComputer
    {
        public float Value { get; set; }
        public UnitMeasures UnitMeasure { get; set; }
    }
}
