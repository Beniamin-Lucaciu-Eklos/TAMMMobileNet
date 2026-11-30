using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class ImageFirstNotTransferredBlockNumberForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_UPDATE };

        public ImageFirstNotTransferredBlockNumberForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ImageFirstNotTransferredBlockNumberForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }
    }
}