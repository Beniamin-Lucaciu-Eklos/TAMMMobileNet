using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.Firmware
{
    public class ImageTransferBlockForUniTSMethod : DLMSMethod<DLMSImageTransferBlockInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_UPDATE };

        public ImageTransferBlockForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 44, 0, 0, 255 }, 18, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSImageTransferBlockInfo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ImageTransferBlockForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return Value.TypedValue; } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }
    }
}
