using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Contracts.Devices;
using System;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute : PushSetupBaseRandomisationStartIntervalForUniTS12Attribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PUSH_SETTINGS_RANDOMISATION_START_INTERVAL_FOR_BILLING_USING_OPENED_VALVE_SETTINGS };

        public PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute(IDevice device)
            : base(new byte[] { 0, 3, 25, 9, 0, 255 }, 40, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PushSetupOnBillingUsingValveOpenedSettingsRandomisationStartIntervalForUniTS12Attribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override IDeviceValue<TimeSpan?> GetRandomAwakeningTime(IDeviceValues values, bool forWriting)
        {
            return forWriting ? values.PushSetupRandomisationStartIntervalOnOpenedValve : values.PushSetupRandomisationStartIntervalOnBillingState;
        }
    }
}
