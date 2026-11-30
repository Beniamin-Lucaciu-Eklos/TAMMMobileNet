using RETIAMM.Comm.Dlms.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Methods.UniTS.General
{
    public class PM1CommutationForUniTSMethod : DLMSMethod<DLMSPM1CommutationScripts>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.RADIO_MODULE };

        public PM1CommutationForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1CommutationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue { get { return TSM.DLMS.TypedValue.CreateSimple((ushort)Value); } }

        protected override void OnAcquireValue(object value)
        {
            // nothing to do here
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            if (valuesForWriting.PM1NetworkStatus.Value == null)
                valuesForWriting.PM1NetworkStatus.SetValue(new UniTSPM1NetworkStatusModeFlags());

            SetValue(valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode) ? DLMSPM1CommutationScripts.FromNonActiveToActive : DLMSPM1CommutationScripts.FromActiveToNonActive);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
           UniTSPM1NetworkStatusModeFlags mode = valuesForReading.PM1NetworkStatus.Value;
           if (mode == null)
               mode = new UniTSPM1NetworkStatusModeFlags();
           mode.SetFlag(DLMSPM1NetworkStatusMode.RFMode, valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode));
           valuesForReading.PM1NetworkStatus.SetValue(mode, ValueException);
        }
    }
}
