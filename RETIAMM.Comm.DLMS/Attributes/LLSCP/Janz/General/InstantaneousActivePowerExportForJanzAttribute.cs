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
    public class InstantaneousActivePowerExportForJanzAttribute : InstantaneousActivePowerExportBaseAttribute
    {
        public InstantaneousActivePowerExportForJanzAttribute(IDevice device)
            : base(new byte[] { 1, 0, 2, 7, 0, 255 }, 3, 2, device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(InstantaneousActivePowerExportForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void ApplyConversionIfNeeded(IDeviceValue<double> deviceValue)
        {
            deviceValue.ApplyConversionIfNeeded();
        }

        protected override UnitMeasures GetUnitMeasure()
        {
            return UnitMeasures.W;
        }
    }
}
