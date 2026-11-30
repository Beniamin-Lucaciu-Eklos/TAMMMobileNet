using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class ChannelConfigurationForDroneKompactReadViewModel : RETIAMMViewModelBase
    {
        public ChannelConfigurationForDroneKompactReadViewModel()
            : this(null, null)
        {
        }

        public ChannelConfigurationForDroneKompactReadViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                Initialize();
                Bind();
                AcceptChanges();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void Initialize()
        {
            ChannelConfigurationStatus = new RETIAMMValueInfo<string>(this, "ChannelConfigurationStatus");
            SamplingInterval = new DeviceValueInfo<string>(this, "ChannelConfigurationStatus", vi => new DeviceDefaultBehavior(vi));
            MinimumThresholdAlarmActivation = new DeviceValueInfo<string>(this, "ChannelConfigurationStatus", vi => new DeviceDefaultBehavior(vi));
            MaximumThresholdAlarmActivation = new DeviceValueInfo<string>(this, "ChannelMaximumThresholdAlarmActivation", vi => new DeviceDefaultBehavior(vi));
        }

        public void Bind(IDeviceValue<EnigmaChannelConfiguration> deviceEnigmaChannelConfiguration)
        {
            var valueChannelConfiguration = deviceEnigmaChannelConfiguration.Value ?? new EnigmaChannelConfiguration();

            bool isChannelEnableStatus = valueChannelConfiguration.ChannelEnableStatus == EnigmaChannelEnableStatus.Enabled;
            var configurationStatusDescription = ResourcesHelper.FindResourceString(isChannelEnableStatus ? "ChannelConfigurationStatusEnabled" : "ChannelConfigurationStatusDisabled");
            ChannelConfigurationStatus.SetValue(configurationStatusDescription);
            var configurationStatusBackgroundBrush = isChannelEnableStatus ? ResourcesHelper.AndroidGreenBrush : ResourcesHelper.DeviceErrorBrush;
            ChannelConfigurationStatus.Behavior.Background = configurationStatusBackgroundBrush;

            SamplingInterval.SetValue(string.Format(ResourcesHelper.FindResourceString("SamplingIntervalMask"), valueChannelConfiguration.SamplingInterval));

            if (valueChannelConfiguration.IsMinimumThresholdAlarmActivationEnabled)
                MinimumThresholdAlarmActivation.SetValue(valueChannelConfiguration.MinimumThresholdAlarmActivation.Value.FormatAsUINumeric());
            else
                MinimumThresholdAlarmActivation.SetValue(ResourcesHelper.FindResourceString("Disabled"));

            if (valueChannelConfiguration.IsMaximumThresholdAlarmActivationEnabled)
                MaximumThresholdAlarmActivation.SetValue(valueChannelConfiguration.MaximumThresholdAlarmActivation.Value.FormatAsUINumeric());
            else
                MaximumThresholdAlarmActivation.SetValue(ResourcesHelper.FindResourceString("Disabled"));
        }

        public RETIAMMValueInfo<string> ChannelConfigurationStatus { get; protected set; }

        public DeviceValueInfo<string> SamplingInterval { get; protected set; }

        public DeviceValueInfo<string> MinimumThresholdAlarmActivation { get; protected set; }

        public DeviceValueInfo<string> MaximumThresholdAlarmActivation { get; protected set; }
    }
}
