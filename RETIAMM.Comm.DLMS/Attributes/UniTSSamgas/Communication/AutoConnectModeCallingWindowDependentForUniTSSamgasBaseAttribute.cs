using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Communication;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Communication
{
    public abstract class AutoConnectModeCallingWindowDependentForUniTSSamgasBaseAttribute : AutoConnectCallingWindowForUniTSAttribute
    {
        public AutoConnectModeCallingWindowDependentForUniTSSamgasBaseAttribute(IDevice device, MicroOperationParam _SupportedMicroOpeParam, ModelParam[] _SupportedModelParams)
            : base(device, _SupportedMicroOpeParam, _SupportedModelParams)
        {
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            bool sacCommunicationEnabled = valuesForWriting.SACCommunicationEnabled.Value;

            if (sacCommunicationEnabled)
            {
                if (valuesForWriting.AwakeningTime1.Value == null)
                {
                    TimeSpan defaultHourForWindow = new TimeSpan(6, 0, 0);
                    valuesForWriting.AwakeningTime1.SetValue(defaultHourForWindow);
                }
            }
            else
            {
                TimeSpan? disabledWindowForOldSamgasFirmwares = null;
                valuesForWriting.AwakeningTime1.SetValue(disabledWindowForOldSamgasFirmwares);
                valuesForWriting.AwakeningTime2.SetValue(disabledWindowForOldSamgasFirmwares);
                valuesForWriting.AwakeningTime3.SetValue(disabledWindowForOldSamgasFirmwares);
                valuesForWriting.AwakeningTime4.SetValue(disabledWindowForOldSamgasFirmwares);
            }

            base.SetValue(valuesForReading, valuesForWriting);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            List<DLMSWindowElement> executionTimes = Value;
            if (executionTimes == null)
                executionTimes = new List<DLMSWindowElement>();

            bool isSamgasAutoConnectModeEnabled = executionTimes.Count > 0 && executionTimes[0] != null && executionTimes[0].AsTimeSpan != null;
            bool isAutoConnectModeEnabled = valuesForReading.SACCommunicationEnabled.IsValid ? valuesForReading.SACCommunicationEnabled.Value : true;
            valuesForReading.SACCommunicationEnabled.SetValue(isSamgasAutoConnectModeEnabled && isAutoConnectModeEnabled);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.SACCommunicationEnabled.SetValue(valuesForWriting.SACCommunicationEnabled.Value, valuesForWriting.SACCommunicationEnabled.ValueException);
        }
    }
}