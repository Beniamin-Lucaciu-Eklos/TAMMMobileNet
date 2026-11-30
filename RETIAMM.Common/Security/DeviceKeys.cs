using RETIAMM.Contracts.Security;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Common.Devices;

namespace RETIAMM.Common.Security
{
    public class DeviceKeys : IDeviceKeys
    {
        public static DeviceKeys Create(DeviceKeysOrigin origin)
        {
            DeviceKeys keys = new DeviceKeys(origin);
            return keys;
        }

        public static DeviceKeys Create(IDeviceKeys keys, DeviceKeysOrigin origin)
        {
            DeviceKeys newKeys = new DeviceKeys(origin)
            {
                KEYT = keys.KEYT,
                KEYC = keys.KEYC,
                USN0 = keys.USN0,
                PWD0 = keys.PWD0,
                USN1 = keys.USN1,
                PWD1 = keys.PWD1
            };

            return newKeys;
        }

        public static DeviceKeys Create(MDMKey mdmKeys, ProtocolVersions protVersion)
        {
            DeviceKeys keys = new DeviceKeys(DeviceKeysOrigin.Downloaded);
            keys.KEYT = mdmKeys.KEY_INSTALLER;
            keys.KEYC = (protVersion & ProtocolVersions.DLMS_LLSCP) != 0 ? Encoding.ASCII.GetBytes(mdmKeys.PSW0).ToHexString() : mdmKeys.KEY_MANAGEMENT;
            keys.KeyGarante = mdmKeys.KEY_GARANTE;
            keys.USN0 = mdmKeys.USN0STR;
            keys.PWD0 = Encoding.ASCII.GetBytes(mdmKeys.PSW0);
            keys.USN1 = mdmKeys.USN1STR;
            keys.PWD1 = mdmKeys.PSW1;
            return keys;
        }

        public static DeviceKeys Create(IDeviceModel model)
        {
            DeviceKeys keys = new DeviceKeys(DeviceKeysOrigin.Default);

            if (model != null)
            {
                keys.KEYT = model.KeyT;
                keys.KEYC = model.KeyC;
                keys.KeyGarante = model.KeyGarante;
                keys.USN0 = model.User0;
                keys.PWD0 = model.User0Password;
            }

            return keys;
        }

        public static DeviceKeys CreateForUser0Password(string user0Password)
        {
            DeviceKeys keys = new DeviceKeys(DeviceKeysOrigin.Default);
            keys.PWD0 = user0Password.ToByteArrayWithZerosIfNull();
            return keys;
        }

        private DeviceKeys(DeviceKeysOrigin origin)
        {
            Origin = origin;
        }

        public void Clear()
        {
            KEYT = null;
            KEYC = null;
            USN0 = null;
            PWD0 = null;
            USN1 = null;
            PWD1 = null;
            KeyGarante = null;
            Origin = DeviceKeysOrigin.None;
        }

        public IDeviceKeys GetValuesFrom(IDeviceKeys other)
        {
            if (other != null)
            {
                KEYT = other.KEYT;
                KEYC = other.KEYC;
                USN0 = other.USN0;
                PWD0 = other.PWD0;
                USN1 = other.USN1;
                PWD1 = other.PWD1;
                KeyGarante = other.KeyGarante;
                Origin = other.Origin;
            }

            return this;
        }

        public virtual IDeviceKeys ShallowCopy()
        {
            DeviceKeys shallowCopy = (DeviceKeys)this.MemberwiseClone();
            return shallowCopy;
        }

        public string KEYT { get; set; }

        public string KEYC { get; set; }

        public string USN0 { get; set; }

        public byte[] PWD0 { get; set; }

        public string USN1 { get; set; }

        public string PWD1 { get; set; }

        public string KeyGarante { get; set; }

        public bool HasKeyT { get { return !KEYT.IsNullOrWhiteSpace(); } }

        public bool HasKeyC { get { return !KEYC.IsNullOrWhiteSpace(); } }

        public bool HasPWD0 { get { return !PWD0.IsNullOrWhiteSpace(); } }

        public DeviceKeysOrigin Origin { get; set; }

        public override string ToString()
        {
            return string.Format("Origin:{0}, KEYT:{1}, KEYC:{2}, USN0:{3}, PWD0:{4}, USN1:{5}, PWD1:{6}", Origin, KEYT, KEYC, USN0, PWD0, USN1, PWD1);
        }
    }
}
