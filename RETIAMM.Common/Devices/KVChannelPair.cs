using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Devices
{
    public class KVChannelPair : KVPair<PhysicalChannelBaudRates, string>
    {
        public KVChannelPair(PhysicalChannelBaudRates key, string value) : base(key, value) { }
    }
}
