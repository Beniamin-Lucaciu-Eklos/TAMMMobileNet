using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Comm.Enigma.Types.DroneKompact;
using RETIAMM.Comm.Enigma.Helpers;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareStatusAttribute : UploadFirmwareBaseAttribute
    {
        public UploadFirmwareStatusAttribute()
            : this(null)
        {
        }

        public UploadFirmwareStatusAttribute(IDevice device)
            : base(0xC0, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(UploadFirmwareStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnWrite(DatagramStream dst)
        {
            //nothing to do here
        }
    }
}