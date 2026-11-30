using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.Controls.General
{
    public class CrossCallReceived
    {
        public NetStatus NetStatus { get; set; }
        public bool IsLedRxOn { get; set; }
        public bool IsLedTxOn { get; set; }
        public string ServerAddress { get; set; }
        public string Statistics { get; set; }
    }
}
