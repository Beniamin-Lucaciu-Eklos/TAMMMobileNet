using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Dlms.Types.General
{
    public class DLMSRFDeviceAddress
    {
        private byte[] Content { get; set; }

        public DLMSRFDeviceAddress(ushort disco)
        {
            Initialize(disco);
        }

        public DLMSRFDeviceAddress(byte[] content)
        {
            Initialize(content);
        }

        private void Initialize(ushort disco)
        {
            byte[] bytesDisco = BitConverter.GetBytes(disco);
            if (!BitConverter.IsLittleEndian)
                Array.Reverse(bytesDisco);

            this.Content = new byte[6];
            Buffer.BlockCopy(bytesDisco, 0, this.Content, 0, 2);
            this.UtilityCode = disco;
            this.InstallerDiscretionalData = new byte[4];
            Buffer.BlockCopy(this.Content, 2, this.InstallerDiscretionalData, 0, 4);
        }

        private void Initialize(byte[] content)
        {
            this.Content = content;
            byte[] bytesDisco = new byte[2];
            this.InstallerDiscretionalData = new byte[4];

            if (this.Content.Length > 0)
            {
                Buffer.BlockCopy(this.Content, 0, bytesDisco, 0, 2);
                this.UtilityCode = BitConverter.ToUInt16(bytesDisco, 0);
                Buffer.BlockCopy(this.Content, 2, this.InstallerDiscretionalData, 0, 4);
            }
        }

        public ushort UtilityCode { get; private set; }

        public byte[] InstallerDiscretionalData { get; private set; }

        public static implicit operator byte[](DLMSRFDeviceAddress deviceAddress)
        {
            return deviceAddress.Content;
        }

        public override string ToString()
        {
            return string.Format("Utility code:{0}, Installer Discretional Data:{1}", this.UtilityCode, this.InstallerDiscretionalData.ToHexString());
        }
    }
}
