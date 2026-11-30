using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSBatteryChangeAuthorization
    {
        public byte AuthorizationFlags { get; set; }
        public ushort Duration { get; set; }
    }
}
