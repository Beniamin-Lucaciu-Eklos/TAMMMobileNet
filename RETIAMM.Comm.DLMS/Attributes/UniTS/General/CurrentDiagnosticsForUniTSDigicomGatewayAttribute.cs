using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class CurrentDiagnosticsForUniTSDigicomGatewayAttribute : CurrentDiagnosticsForUniTSGatewaysAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CURRENT_DIAGNOSTIC_DIGICOM_GATEWAY };

        public CurrentDiagnosticsForUniTSDigicomGatewayAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForUniTSDigicomGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            ushort rawValue = (ushort)value;
            AcquireRawValue(rawValue);
        }
    }
}