using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class RestorePreviousFirmwareVersionAttribute : UploadFirmwareBaseAttribute
    {
        public RestorePreviousFirmwareVersionAttribute()
            : this(null)
        {
        }

        public RestorePreviousFirmwareVersionAttribute(IDevice device)
            : base(0xC5, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(RestorePreviousFirmwareVersionAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(DatagramStream dst)
        {
            //nothing to do here
        }
    }
}