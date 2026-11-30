using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute : NonMetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_NM;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_NM_ASCII };

        public NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionAsciiFormatForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
        }
    }
}