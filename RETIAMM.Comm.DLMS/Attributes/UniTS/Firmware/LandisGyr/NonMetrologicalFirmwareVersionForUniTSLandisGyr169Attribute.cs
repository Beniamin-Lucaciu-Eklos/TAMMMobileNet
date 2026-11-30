using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware.LandisGyr
{
    public class NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute : NonMetrologicalFirmwareVersionForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_NM_LANDISGYR_169 };

        public NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(NonMetrologicalFirmwareVersionForUniTSLandisGyr169Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            this.Value = string.Format("{0}.{1}.{2}.{3}", bytes[0], bytes[1], bytes[2], bytes[3]);
        }
    }
}