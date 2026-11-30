using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class CurrentDiagnosticsForUniTSGatewaysAttribute : CurrentDiagnosticsForUniTSAttribute
    {
        protected static readonly new MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.CURRENT_DIAGNOSTIC;
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CURRENT_DIAGNOSTIC_GATEWAY };

        public CurrentDiagnosticsForUniTSGatewaysAttribute(IDevice device)
            : base(device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        protected CurrentDiagnosticsForUniTSGatewaysAttribute(IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(device, microOpeParam, modelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentDiagnosticsForUniTSGatewaysAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte content = (byte)value;
            AcquireRawValue(content);
        }

        protected void AcquireRawValue(ushort rawValue)
        {
            this.Value = new CurrentDiagnosticsFlags();

            this.Value.SetFlag(CurrentDiagnosticsValues.ClockSynchronizationFailed, (rawValue & (1 << 0)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.Sync, (rawValue & (1 << 1)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.GenericFailureOrSevereSoftwareError, (rawValue & (1 << 2)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.MemoryError, (rawValue & (1 << 3)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.CopyOfLeastSignificantBitOfUNITSDeviceStatus, (rawValue & (1 << 4)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.BatteryLevelLessThan10Percent, (rawValue & (1 << 5)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.TamperingDetected, (rawValue & (1 << 6)) != 0);
            this.Value.SetFlag(CurrentDiagnosticsValues.DaylightSavingsActive, (rawValue & (1 << 7)) != 0);
        }
    }
}