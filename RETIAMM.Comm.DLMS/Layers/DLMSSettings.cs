using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Layers
{
    public class DLMSSettings : HDLCSettings
    {
        public new const int DefaultTimeoutMsecs = 8000;
        public new const int DefaultRetries = 3;

        public static readonly byte[] LocalSystemTitleForPublic = new byte[8] { 0x49, 0x53, 0x4C, 0x45, 0x30, 0x30, 0x30, 0x31 };
        public static readonly byte[] LocalSystemTitleForInstallerMaintainer = new byte[8] { 0x49, 0x4E, 0x53, 0x54, 0x41, 0x4C, 0x4C, 0x45 };
        public static readonly byte[] LocalSystemTitleForManagement = new byte[8] { 0x53, 0x41, 0x43, 0x53, 0x41, 0x43, 0x53, 0x41 };
        public static readonly byte[] LocalSystemTitleForPublicMeterItaliaEFEG4 = new byte[8] { 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0, 0x0 };
        public static readonly byte DefaultUserID = 0x64;

        public DLMSSettings(IDeviceIdentity identity, DeviceAssociationType associationType, int timeout, int connectionRetries,
                            IPhysicalConnectionSettings physicalSettings, bool avoidPacketSegmentation, byte[] key)
            : base(identity, associationType, timeout, connectionRetries, physicalSettings, DefaultMaxPDU, avoidPacketSegmentation)
        {
            Key = key;
            IdentityData = new DLMSIdentityData(identity);
        }

        public DLMSIdentityData IdentityData { get; private set; }

        public byte[] Key { get; protected set; }

        public bool OmitQueryPublicInfo { get; set; }

        public override DLMSSettings ShallowCopy<DLMSSettings>()
        {
            DLMSSettings shallowCopy = (DLMSSettings)this.MemberwiseClone();
            return shallowCopy;
        }
    }
}