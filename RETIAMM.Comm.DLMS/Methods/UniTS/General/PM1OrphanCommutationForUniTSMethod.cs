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
    public class PM1OrphanCommutationForUniTSMethod : DLMSMethod<DLMSPM1CommutationScripts>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_ORFANO };

        public PM1OrphanCommutationForUniTSMethod(IDevice device)
            : base(new byte[] { 0, 0, 10, 0, 0, 255 }, 9, 1, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1OrphanCommutationForUniTSMethod), SupportedMicroOpeParam, SupportedModelParams);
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

            SetValue(valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano) ? DLMSPM1CommutationScripts.EnterPM1OrphanMode : DLMSPM1CommutationScripts.LeavePM1OrphanMode);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
           UniTSPM1NetworkStatusModeFlags mode = valuesForReading.PM1NetworkStatus.Value;
           if (mode == null)
               mode = new UniTSPM1NetworkStatusModeFlags();
           mode.SetFlag(DLMSPM1NetworkStatusMode.Orfano, valuesForWriting.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano));
           valuesForReading.PM1NetworkStatus.SetValue(mode, ValueException);
        }
    }
}
