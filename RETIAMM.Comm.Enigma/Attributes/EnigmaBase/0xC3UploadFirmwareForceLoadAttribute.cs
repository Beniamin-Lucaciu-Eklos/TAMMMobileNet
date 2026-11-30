using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareForceLoadAttribute : UploadFirmwareBaseAttribute
    {
        public UploadFirmwareForceLoadAttribute()
            : this(null)
        {
        }

        public UploadFirmwareForceLoadAttribute(IDevice device)
            : base(0xC3, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(UploadFirmwareForceLoadAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(DatagramStream dst)
        {
            //nothing to do here
        }
    }
}