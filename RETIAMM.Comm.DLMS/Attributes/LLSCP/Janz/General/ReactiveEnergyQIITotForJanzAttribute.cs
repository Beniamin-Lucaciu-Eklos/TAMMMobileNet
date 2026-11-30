using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.General
{
    public class ReactiveEnergyQIITotForJanzAttribute : ReactiveEnergyQIITotBaseAttribute
    {
        public ReactiveEnergyQIITotForJanzAttribute(IDevice device)
            : base(new byte[] { 1, 0, 6, 8, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ReactiveEnergyQIITotForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.ApplyConversionIfNeeded();
        }

        protected override UnitMeasures GetUnitMeasure()
        {
            return UnitMeasures.Varh;
        }
    }
}
