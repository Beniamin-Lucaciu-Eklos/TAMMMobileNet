using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Types
{
    public class ModemStatusInfo
    {
        public byte ModemStatus { get; set; }
        public byte CallStatus { get; set; }
        public byte SmsStatus { get; set; }
    }
}
