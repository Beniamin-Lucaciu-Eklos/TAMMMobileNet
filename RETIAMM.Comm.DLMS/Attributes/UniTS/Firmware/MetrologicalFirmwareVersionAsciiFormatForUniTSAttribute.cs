using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute : MetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_M;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_M_ASCII };

        public MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalFirmwareVersionAsciiFormatForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
        }
    }
}
