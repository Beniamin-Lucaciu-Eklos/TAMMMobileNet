using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Modbus.Types.FIO
{
    interface IModbusFIOCommandResultEvaluator
    {
        void CheckResult();
    }
}
