using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectRepetitionDelayForUniTSAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.WAKE_UP_REPETITION_DELAY;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP_REPETITION_DELAY };

        public const ushort DefaultRepetitionDelay = 10;

        public AutoConnectRepetitionDelayForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 4, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectRepetitionDelayForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(DefaultRepetitionDelay);
        }
    }
}
