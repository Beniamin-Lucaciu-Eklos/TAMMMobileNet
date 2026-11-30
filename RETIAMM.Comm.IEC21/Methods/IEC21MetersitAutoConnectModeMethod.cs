using RETIAMM.Comm.IEC21.Attributes.Metersit.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Methods
{
    public class IEC21MetersitAutoConnectModeMethod : IEC21MetersitDeviceStatusBaseAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.ENABLE_SAC_COMMUNICATION };

        public IEC21MetersitAutoConnectModeMethod(IDevice device)
            : base(device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitAutoConnectModeMethod), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.SACCommunicationEnabled.Value ? DeviceStatus.Normal : DeviceStatus.NotConfigured);
        }
    }
}
