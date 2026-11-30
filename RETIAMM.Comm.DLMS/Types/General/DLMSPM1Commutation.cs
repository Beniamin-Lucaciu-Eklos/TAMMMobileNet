using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public enum DLMSPM1CommutationScripts : ushort
    {
        FromNonActiveToActive = 6,
        FromActiveToNonActive = 7,
        EnterPM1OrphanMode = 8,
        LeavePM1OrphanMode = 9,
    }
}
