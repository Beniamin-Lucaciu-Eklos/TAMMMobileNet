using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Enigma.Types
{
    public struct FourChannelsConfiguration
    {
        public IDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration1 { get; set; }
        public IDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration2 { get; set; }
        public IDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration3 { get; set; }
        public IDeviceValue<EnigmaChannelConfiguration> ChannelConfiguration4 { get; set; }
    }
}
