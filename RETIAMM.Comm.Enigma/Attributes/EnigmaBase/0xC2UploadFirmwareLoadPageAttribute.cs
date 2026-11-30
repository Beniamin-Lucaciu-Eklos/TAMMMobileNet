using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM.Enigma;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class UploadFirmwareLoadPageAttribute : UploadFirmwareBaseAttribute
    {
        private ushort _currentPageNumber;
        private byte[] _currentPage;

        public UploadFirmwareLoadPageAttribute()
            : this(null)
        {
        }

        public UploadFirmwareLoadPageAttribute(IDevice device)
            : base(0xC2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(UploadFirmwareLoadPageAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            _currentPageNumber = valuesForWriting.Enigma.FirmwareToBeUploaded.Value.CurrentPageNumber;
            _currentPage  = valuesForWriting.Enigma.FirmwareToBeUploaded.Value.CurrentPage;
        }

        protected override void OnWrite(DatagramStream dst)
        {
            dst.WriteBEUShort(_currentPageNumber);
            dst.WriteBytes(_currentPage, _currentPage.Length);
        }
    }
}