using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Ctr.Layers
{
    public class CtrSettings : LayerSettingsBase
    {
        public const int DefaultTimeout = 15000;
        public const int DefaultRetries = 3;
        public const int DefaultBaudRate = 1;
        public const StopBits DefaultStopBits = StopBits.One;
        public const Handshake DefaultHandshake = Handshake.None;

        public CtrSettings(int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings,
                            Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
            : base(timeout, connectionRetries, physicalSettings, keepConnectionOpened, keepPhysicalLayerOpened)
        {
        }

        public override CtrSettings ShallowCopy<CtrSettings>()
        {
            CtrSettings shallowCopy = (CtrSettings)this.MemberwiseClone();
            return shallowCopy;
        }
    }
}
