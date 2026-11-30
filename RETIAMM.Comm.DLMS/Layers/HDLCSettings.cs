using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using System.IO.Ports;

namespace RETIAMM.Comm.Dlms.Layers
{
    public class HDLCSettings : LayerSettingsBase
    {
        public const uint DefaultTimeoutMsecs = 8000;
        public const int DefaultRetries = 2;
        public const int DefaultBaudRate = 9600;
        public const StopBits DefaultStopBits = StopBits.One;
        public const Handshake DefaultHandshake = Handshake.None;
        public const uint DefaultMaxPDU = 4096;

        public const uint ClientIDManagement = 1;
        public const uint ClientIDPublic = 16;
        public const uint ClientIDInstallerMaintainer = 3;

        public HDLCSettings(IDeviceIdentity identity, DeviceAssociationType associationType, int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings)
            : this(identity, associationType, timeout, connectionRetries, physicalSettings, DefaultMaxPDU, false)
        {
        }

        public HDLCSettings(IDeviceIdentity identity, DeviceAssociationType associationType, int timeout, int connectionRetries, IPhysicalConnectionSettings physicalSettings, uint maxPDU, bool avoidPacketSegmentation)
            : base(timeout, connectionRetries, physicalSettings, () => false, () => false)
        {
            Identity = identity;
            AssociationType = associationType;
            MaxPDU = maxPDU;
            AvoidPacketSegmentation = avoidPacketSegmentation;
        }

        public IDeviceIdentity Identity { get; set; }

        public DeviceAssociationType AssociationType { get; set; }

        //TMBL [FW] CR Start Point
        public bool AvoidPacketSegmentation { get; protected set; }

        public uint MaxPDU { get; protected set; }

        public override HDLCSettings ShallowCopy<HDLCSettings>()
        {
            HDLCSettings shallowCopy = (HDLCSettings)this.MemberwiseClone();
            return shallowCopy;
        }
    }
}