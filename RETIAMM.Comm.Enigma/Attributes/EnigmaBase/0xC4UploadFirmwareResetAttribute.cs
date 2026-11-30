using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareResetAttribute : UploadFirmwareBaseAttribute
    {
        public UploadFirmwareResetAttribute()
            : this(null)
        {
        }

        public UploadFirmwareResetAttribute(IDevice device)
            : base(0xC4, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(UploadFirmwareResetAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(DatagramStream dst)
        {
            //nothing to do here
        }
    }
}