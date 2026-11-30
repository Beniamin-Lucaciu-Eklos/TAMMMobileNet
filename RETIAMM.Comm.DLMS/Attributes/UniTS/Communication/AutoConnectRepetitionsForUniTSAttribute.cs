using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectRepetitionsForUniTSAttribute : DLMSByteAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.WAKE_UP_REPETITIONS;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WAKE_UP_REPETITIONS };

        public const byte DefaultRepetitions = 0;

        public AutoConnectRepetitionsForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 3, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectRepetitionsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(DefaultRepetitions);
        }
    }
}