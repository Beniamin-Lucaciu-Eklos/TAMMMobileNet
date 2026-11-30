using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class ChannelsConfigurationForDroneKompactViewModel : RETIAMMViewModelBase
    {
        public ChannelsConfigurationForDroneKompactViewModel()
             : this(null, null)
        {
        }

        public ChannelsConfigurationForDroneKompactViewModel(DeviceActivityWriteBaseViewModel parent, string propertyName)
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
            Channel1Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel1Configuration");
            Channel2Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel2Configuration");
            Channel3Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel3Configuration");
            Channel4Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel4Configuration");
            Channel5Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel5Configuration");
            Channel6Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel6Configuration");
            Channel7Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel7Configuration");
            Channel8Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel8Configuration");
            Channel9Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel9Configuration");
            Channel10Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel10Configuration");
            Channel11Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel11Configuration");
            Channel12Configuration = new ChannelConfigurationForDroneKompactViewModel(this, "Channel12Configuration");
        }

        public void SetupValidations(RETIAMMViewModelBase context, bool isSupported)
        {
            Channel1Configuration.SetupValidations(context, isSupported);
            Channel2Configuration.SetupValidations(context, isSupported);
            Channel3Configuration.SetupValidations(context, isSupported);
            Channel4Configuration.SetupValidations(context, isSupported);
            Channel5Configuration.SetupValidations(context, isSupported);
            Channel6Configuration.SetupValidations(context, isSupported);
            Channel7Configuration.SetupValidations(context, isSupported);
            Channel8Configuration.SetupValidations(context, isSupported);
            Channel9Configuration.SetupValidations(context, isSupported);
            Channel10Configuration.SetupValidations(context, isSupported);
            Channel11Configuration.SetupValidations(context, isSupported);
            Channel12Configuration.SetupValidations(context, isSupported);
        }

        public void Bind(IEnigmaDeviceValues enigmaDeviceValues)
        {
            Channel1Configuration.Bind(enigmaDeviceValues.Channel1Configuration.Value, enigmaDeviceValues.Channel1Configuration.Value, true);
            Channel2Configuration.Bind(enigmaDeviceValues.Channel2Configuration.Value, enigmaDeviceValues.Channel2Configuration.Value, false);
            Channel3Configuration.Bind(enigmaDeviceValues.Channel3Configuration.Value, enigmaDeviceValues.Channel3Configuration.Value, false);
            Channel4Configuration.Bind(enigmaDeviceValues.Channel4Configuration.Value, enigmaDeviceValues.Channel4Configuration.Value, false);
            Channel5Configuration.Bind(enigmaDeviceValues.Channel5Configuration.Value, enigmaDeviceValues.Channel5Configuration.Value, false);
            Channel6Configuration.Bind(enigmaDeviceValues.Channel6Configuration.Value, enigmaDeviceValues.Channel6Configuration.Value, false);
            Channel7Configuration.Bind(enigmaDeviceValues.Channel7Configuration.Value, enigmaDeviceValues.Channel7Configuration.Value, false);
            Channel8Configuration.Bind(enigmaDeviceValues.Channel8Configuration.Value, enigmaDeviceValues.Channel8Configuration.Value, false);
            Channel9Configuration.Bind(enigmaDeviceValues.Channel9Configuration.Value, enigmaDeviceValues.Channel9Configuration.Value, false);
            Channel10Configuration.Bind(enigmaDeviceValues.Channel10Configuration.Value, enigmaDeviceValues.Channel10Configuration.Value, false);
            Channel11Configuration.Bind(enigmaDeviceValues.Channel11Configuration.Value, enigmaDeviceValues.Channel11Configuration.Value, false);
            Channel12Configuration.Bind(enigmaDeviceValues.Channel12Configuration.Value, enigmaDeviceValues.Channel12Configuration.Value, false);
        }

        public void OnSetupActivityForWriting(IEnigmaDeviceValues enigmaValues)
        {
            enigmaValues.Channel1Configuration.SetValue(Channel1Configuration.GetValue());
            enigmaValues.Channel2Configuration.SetValue(Channel2Configuration.GetValue());
            enigmaValues.Channel3Configuration.SetValue(Channel3Configuration.GetValue());
            enigmaValues.Channel4Configuration.SetValue(Channel4Configuration.GetValue());
            enigmaValues.Channel5Configuration.SetValue(Channel5Configuration.GetValue());
            enigmaValues.Channel6Configuration.SetValue(Channel6Configuration.GetValue());
            enigmaValues.Channel7Configuration.SetValue(Channel7Configuration.GetValue());
            enigmaValues.Channel8Configuration.SetValue(Channel8Configuration.GetValue());
            enigmaValues.Channel9Configuration.SetValue(Channel9Configuration.GetValue());
            enigmaValues.Channel10Configuration.SetValue(Channel10Configuration.GetValue());
            enigmaValues.Channel11Configuration.SetValue(Channel11Configuration.GetValue());
            enigmaValues.Channel12Configuration.SetValue(Channel12Configuration.GetValue());
        }

        public ChannelConfigurationForDroneKompactViewModel Channel1Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel2Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel3Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel4Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel5Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel6Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel7Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel8Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel9Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel10Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel11Configuration { get; protected set; }

        public ChannelConfigurationForDroneKompactViewModel Channel12Configuration { get; protected set; }
    }
}
