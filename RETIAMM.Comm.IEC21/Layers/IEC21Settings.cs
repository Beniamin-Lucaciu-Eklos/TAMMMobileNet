using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Layers
{
    public class IEC21Settings : LayerSettingsBase
    {
        public const int DefaultTimeout = 5000;
        public const int DefaultRetries = 3;

        public const int DefaultMetersitBaudRate = 9600;
        public const StopBits DefaultMetersitStopBits = StopBits.One;
        public const Handshake DefaultMetersitHandshake = Handshake.None;

        public const int DefaultCeweBaudRate = 9600;
        public const StopBits DefaultCeweStopBits = StopBits.One;
        public const Handshake DefaultCeweHandshake = Handshake.None;

        public const uint DefaultMaxPDU = 1024;

        public IEC21Settings(int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings,
                                Func<bool> keepConnectionOpened, Func<bool> keepPhysicalLayerOpened)
            : base(timeout, connectionRetries, physicalSettings, keepConnectionOpened, keepPhysicalLayerOpened)
        {
            MaxPDU = DefaultMaxPDU;
        }

        public uint MaxPDU { get; protected set; }

        public override IEC21Settings ShallowCopy<IEC21Settings>()
        {
            IEC21Settings shallowCopy = (IEC21Settings)this.MemberwiseClone();
            return shallowCopy;
        }
    }
}