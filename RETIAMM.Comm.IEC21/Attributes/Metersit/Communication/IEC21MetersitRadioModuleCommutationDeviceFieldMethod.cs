using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.IEC21.Attributes.Metersit.General;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitRadioModuleCommutationDeviceFieldMethod : IEC21MetersitDeviceStatusBaseAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.RADIO_MODULE };

        public IEC21MetersitRadioModuleCommutationDeviceFieldMethod(IDevice device)
            : base(device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitRadioModuleCommutationDeviceFieldMethod), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForReading.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ? DeviceStatus.Normal : DeviceStatus.NotConfigured);
        }
    }
}