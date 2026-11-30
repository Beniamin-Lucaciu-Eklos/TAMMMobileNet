using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Firmware
{
    public class ActiveCoreFirmwareVersionForJanzAttribute : MetrologicalFirmwareVersionAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_M;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_M };

        public ActiveCoreFirmwareVersionForJanzAttribute(IDevice device)
            : base(new byte[] { 1, 0, 0, 2, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActiveCoreFirmwareVersionForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
        }
    }
}
