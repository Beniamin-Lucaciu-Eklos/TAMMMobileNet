using RETIAMM.Comm.Ctr.HAL.Common;
using RETIAMM.Comm.Ctr.HAL.PersistentStore;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Comm.Ctr.HAL.Strategies;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.HAL.Helpers
{
    public static class UnpackHelper
    {
        public static int Unpack(ref CTRPacket packetInfo, byte[] packetData, int nRxBytes, IDeviceModel model)
        {
            CTRBaseProtocol protocol = CtrHelper.GetProtocol(model);
            return protocol.Unpack(ref packetInfo, packetData, nRxBytes);
        }
    }
}
