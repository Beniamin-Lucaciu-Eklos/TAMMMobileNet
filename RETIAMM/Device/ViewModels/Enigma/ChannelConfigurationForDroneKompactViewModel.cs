using RETIAMM.Common;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.CustomUI;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Extensions;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class ChannelConfigurationForDroneKompactViewModel : RETIAMMViewModelBase
    {
        private DeviceValueInfo<EnigmaChannelConfiguration> _originalValue;
        private string _channelConfigurationDescription;

        public ChannelConfigurationForDroneKompactViewModel()
             : this(null, null)
        {
        }

        public ChannelConfigurationForDroneKompactViewModel(RETIAMMViewModelBase parent, string propertyName)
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
            _channelConfigurationDescription = ClientResources.FindResourceString(PropertyName);
            _originalValue = new DeviceValueInfo<EnigmaChannelConfiguration>(this, "DeviceEnigmaChannelConfiguration");
            //_originalValue.Value = new EnigmaChannelConfiguration(null); //EX999 null?
            IsMinimumThresholdAlarmActivationAndChannelEnabled = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("IsMinimumThresholdAlarmActivationAndChannelEnabled"));

            IsChannelEnabled = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("IsChannelEnabled"));
            IsChannelEnabled.ValueChanged += new EventHandler<EventArgs>(IsChannelEnabled_ValueChanged).MakeWeak(eh => IsChannelEnabled.ValueChanged -= eh);

            ContinuousLogEnabled = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("ContinuousLogEnabled"));

            SamplingInterval = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("SamplingInterval"));
            SamplingIntervalDescription = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("SamplingIntervalDescription"));
            MinimumThresholdAlarmActivation = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("MinimumThresholdAlarmActivation"));
            IsMinimumThresholdAlarmActivationEnabled = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("IsMinimumThresholdAlarmActivationEnabled"));
            IsMinimumThresholdAlarmActivationEnabled.ValueChanged += new EventHandler<EventArgs>(IsMinimumThresholdAlarmActivationEnabled_ValueChanged).MakeWeak(eh => IsMinimumThresholdAlarmActivationEnabled.ValueChanged -= eh);
            MaximumThresholdAlarmActivation = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("MaximumThresholdAlarmActivation"));
            IsMaximumThresholdAlarmActivationEnabled = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("IsMaximumThresholdAlarmActivationEnabled"));
            IsMaximumThresholdAlarmActivationEnabled.ValueChanged += new EventHandler<EventArgs>(IsMaximumThresholdAlarmActivationEnabled_ValueChanged).MakeWeak(eh => IsMaximumThresholdAlarmActivationEnabled.ValueChanged -= eh);
        }

        public void SetupValidations(RETIAMMViewModelBase context, bool isSupported)
        {
            IsChannelEnabled.SetValidationContext(context);

            context.AddValidationForMismatch(() => IsChannelEnabled)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (_originalValue.IsValid)
                    {
                        var wasChannelEnabled = _originalValue.Value.With(x => x.ChannelEnableStatus) == EnigmaChannelEnableStatus.Enabled;
                        isMismatch = IsChannelEnabled.Value != wasChannelEnabled;
                    }

                    return isMismatch;
                })
                .ExceptWhenNot(() => isSupported);

            ContinuousLogEnabled.SetValidationContext(context);
            context.AddValidationForMismatch(() => ContinuousLogEnabled)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (_originalValue.IsValid)
                    {
                        var wasContinuousLogEnabled = _originalValue.Value.With(x => x.ContinuousLogEnabled);
                        isMismatch = ContinuousLogEnabled.Value != wasContinuousLogEnabled;
                    }

                    return isMismatch;
                })
                .ExceptWhenNot(() => isSupported);

            SamplingInterval.SetValidationContext(context);

            context.AddValidationForFatal(() => SamplingInterval)
                .When(() => SamplingInterval.Value.IsNullOrWhiteSpace())
                .ExceptWhen(() => !isSupported || !IsChannelEnabled.Value);

            context.AddValidationForMismatch(() => SamplingInterval)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (_originalValue.IsValid)
                    {
                        var deviceSamplingInterval = _originalValue.Value.With(x => x.SamplingInterval);
                        var samplingInterval = SamplingInterval.Value.TryParseAsUshort();

                        isMismatch = samplingInterval != deviceSamplingInterval;
                    }

                    return isMismatch;
                })
                .ExceptWhen(() => !isSupported || !IsChannelEnabled.Value);


            IsMinimumThresholdAlarmActivationEnabled.SetValidationContext(context);

            context.AddValidationForMismatch(() => IsMinimumThresholdAlarmActivationEnabled)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (_originalValue.IsValid)
                    {
                        var wasMinimumThresholdEnabled = _originalValue.Value.With(x => x.IsMinimumThresholdAlarmActivationEnabled);
                        isMismatch = IsMinimumThresholdAlarmActivationEnabled.Value != wasMinimumThresholdEnabled;
                    }

                    return isMismatch;
                })
                .ExceptWhenNot(() => isSupported);


            MinimumThresholdAlarmActivation.SetValidationContext(context);

            context.AddValidationForFatal(() => MinimumThresholdAlarmActivation)
                .When(() => MinimumThresholdAlarmActivation.Value.IsNullOrWhiteSpace())
                .ExceptWhen(() => !isSupported || !IsChannelEnabled.Value || !IsMinimumThresholdAlarmActivationEnabled.Value);

            context.AddValidationForMismatch(() => MinimumThresholdAlarmActivation)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (_originalValue.IsValid)
                    {
                        var deviceMinimumThresholdAlarmActivation = _originalValue.Value.With(x => x.MinimumThresholdAlarmActivation);
                        var minimumThresholdAlarmActivation = MinimumThresholdAlarmActivation.Value.TryParseAsFloat();

                        isMismatch = minimumThresholdAlarmActivation != deviceMinimumThresholdAlarmActivation;
                    }

                    return isMismatch;
                })
                .ExceptWhen(() => !isSupported || !IsChannelEnabled.Value || !IsMinimumThresholdAlarmActivationEnabled.Value);

            IsMaximumThresholdAlarmActivationEnabled.SetValidationContext(context);
            context.AddValidationForMismatch(() => IsMaximumThresholdAlarmActivationEnabled)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (_originalValue.IsValid)
                    {
                        var wasMaximumThresholdAlarmActivationEnabled = _originalValue.Value.With(x => x.IsMaximumThresholdAlarmActivationEnabled);
                        isMismatch = IsMaximumThresholdAlarmActivationEnabled.Value != wasMaximumThresholdAlarmActivationEnabled;
                    }

                    return isMismatch;
                })
                .ExceptWhenNot(() => isSupported);


            MaximumThresholdAlarmActivation.SetValidationContext(context);
            context.AddValidationForFatal(() => MaximumThresholdAlarmActivation)
                .When(() => MaximumThresholdAlarmActivation.Value.IsNullOrWhiteSpace())
                .ExceptWhen(() => !isSupported || !IsChannelEnabled.Value || !IsMaximumThresholdAlarmActivationEnabled.Value);
            context.AddValidationForMismatch(() => MaximumThresholdAlarmActivation)
                .When(() =>
                {
                    bool isMismatch = false;
                    if (_originalValue.IsValid)
                    {
                        var deviceMaximumThresholdAlarmActivation = _originalValue.Value.With(x => x.MaximumThresholdAlarmActivation);
                        var maximumThresholdAlarmActivation = MaximumThresholdAlarmActivation.Value.TryParseAsFloat();

                        isMismatch = maximumThresholdAlarmActivation != deviceMaximumThresholdAlarmActivation;
                    }

                    return isMismatch;
                })
                .ExceptWhen(() => !isSupported || !IsChannelEnabled.Value || !IsMaximumThresholdAlarmActivationEnabled.Value);
        }

        public void Bind(EnigmaChannelConfiguration currentValue, EnigmaChannelConfiguration originalValue, bool useSamplingIntervalAsACAlgorithmInterval)
        {
            using (MaskChanges())
            {
                base.Bind();

                if (originalValue == null)
                    originalValue = new EnigmaChannelConfiguration();

                _originalValue.SetValue(originalValue);

                IsChannelEnabled.SetValue(originalValue.ChannelEnableStatus == EnigmaChannelEnableStatus.Enabled);
                ContinuousLogEnabled.SetValue(originalValue.ContinuousLogEnabled);

                SamplingInterval.SetValue(originalValue.SamplingInterval.ToString());
                if (useSamplingIntervalAsACAlgorithmInterval)
                    SamplingIntervalDescription.SetValue(ClientResources.FindResourceString("ACFrequencyAlgorithmInterval"));
                else
                    SamplingIntervalDescription.SetValue(ClientResources.FindResourceString("SamplingInterval"));

                MinimumThresholdAlarmActivation.SetValue(originalValue.MinimumThresholdAlarmActivation.ToString());
                IsMinimumThresholdAlarmActivationEnabled.SetValue(originalValue.IsMinimumThresholdAlarmActivationEnabled);

                AssignIsMinimumThresholdAlarmActivationAndChannelEnabledValue();

                MaximumThresholdAlarmActivation.SetValue(originalValue.MaximumThresholdAlarmActivation.ToString());
                IsMaximumThresholdAlarmActivationEnabled.SetValue(originalValue.IsMaximumThresholdAlarmActivationEnabled);

                AssignIsMaximumThresholdAlarmActivationEnabledValue();
                AssignContinuousLogEnabledDescription();
            }

            Validate();
        }

        private void IsChannelEnabled_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    ContinuousLogEnabled.SetValue(IsChannelEnabled.Value);
                    SamplingInterval.ValidationContext.Validate(SamplingInterval.PropertyName, SamplingInterval);
                    MinimumThresholdAlarmActivation.ValidationContext.Validate(MinimumThresholdAlarmActivation.PropertyName, MinimumThresholdAlarmActivation);
                    IsMinimumThresholdAlarmActivationEnabled.ValidationContext.Validate(IsMinimumThresholdAlarmActivationEnabled.PropertyName, IsMinimumThresholdAlarmActivationEnabled);
                    AssignIsMinimumThresholdAlarmActivationAndChannelEnabledValue();
                    MaximumThresholdAlarmActivation.ValidationContext.Validate(MaximumThresholdAlarmActivation.PropertyName, MaximumThresholdAlarmActivation);
                    IsMaximumThresholdAlarmActivationEnabled.ValidationContext.Validate(IsMaximumThresholdAlarmActivationEnabled.PropertyName, IsMaximumThresholdAlarmActivationEnabled);
                    AssignIsMaximumThresholdAlarmActivationEnabledValue();
                    AssignContinuousLogEnabledDescription();
                }
            }
        }

        private void AssignContinuousLogEnabledDescription()
        {
            ContinuousLogEnabledDescription = IsChannelEnabled.Value ? _channelConfigurationDescription :
                string.Format(ClientResources.FindResourceString("ChannelConfigurationDisabledFormat"), _channelConfigurationDescription);
        }

        private void AssignIsMinimumThresholdAlarmActivationAndChannelEnabledValue()
        {
            IsMinimumThresholdAlarmActivationAndChannelEnabled.SetValue(IsChannelEnabled.Value && IsMinimumThresholdAlarmActivationEnabled.Value);
        }

        private void AssignIsMaximumThresholdAlarmActivationEnabledValue()
        {
            IsMaximumThresholdAlarmActivationEnabled.SetValue(IsChannelEnabled.Value && IsMaximumThresholdAlarmActivationEnabled.Value);
        }

        private void IsMinimumThresholdAlarmActivationEnabled_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    AssignIsMinimumThresholdAlarmActivationAndChannelEnabledValue();
                    MinimumThresholdAlarmActivation.ValidationContext.Validate(MinimumThresholdAlarmActivation.PropertyName, MinimumThresholdAlarmActivation);
                }
            }
        }

        private void IsMaximumThresholdAlarmActivationEnabled_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                using (MaskChanges())
                {
                    AssignIsMaximumThresholdAlarmActivationEnabledValue();
                    MaximumThresholdAlarmActivation.ValidationContext.Validate(MaximumThresholdAlarmActivation.PropertyName, MaximumThresholdAlarmActivation);
                }
            }
        }

        public EnigmaChannelConfiguration GetValue()
        {
            EnigmaChannelConfiguration channelConfiguration = new EnigmaChannelConfiguration();

            channelConfiguration.ChannelEnableStatus = IsChannelEnabled.Value ? EnigmaChannelEnableStatus.Enabled : EnigmaChannelEnableStatus.Disabled;
            channelConfiguration.SamplingInterval = SamplingInterval.Value.TryParseAsUshort().Value;

            if (IsMinimumThresholdAlarmActivationEnabled.Value)
            {
                channelConfiguration.MinimumThresholdAlarmActivation = (float)Math.Round(MinimumThresholdAlarmActivation.Value.TryParseAsFloat().Value, 3);
            }
            else
                channelConfiguration.MinimumThresholdAlarmActivation = null;

            if (IsMaximumThresholdAlarmActivationEnabled.Value)
            {
                channelConfiguration.MaximumThresholdAlarmActivation = (float)Math.Round(MaximumThresholdAlarmActivation.Value.TryParseAsFloat().Value, 3);
            }
            else
                channelConfiguration.MaximumThresholdAlarmActivation = null;

            channelConfiguration.ContinuousLogEnabled = ContinuousLogEnabled.Value;

            return channelConfiguration;
        }

        public RETIAMMValueInfo<bool> IsChannelEnabled { get; protected set; }

        private string _continuousLogEnabledDescription;
        public string ContinuousLogEnabledDescription
        {
            get { return _continuousLogEnabledDescription; }
            set { _continuousLogEnabledDescription = value; OnPropertyChanged(() => ContinuousLogEnabledDescription); }
        }
        public RETIAMMValueInfo<bool> ContinuousLogEnabled { get; protected set; }

        public RETIAMMValueInfo<bool> IsMinimumThresholdAlarmActivationAndChannelEnabled { get; protected set; }

        public RETIAMMValueInfo<string> SamplingInterval { get; protected set; }
        public RETIAMMValueInfo<string> SamplingIntervalDescription { get; protected set; }

        public RETIAMMValueInfo<string> MinimumThresholdAlarmActivation { get; protected set; }
        public RETIAMMValueInfo<bool> IsMinimumThresholdAlarmActivationEnabled { get; protected set; }

        public RETIAMMValueInfo<string> MaximumThresholdAlarmActivation { get; protected set; }
        public RETIAMMValueInfo<bool> IsMaximumThresholdAlarmActivationEnabled { get; protected set; }
    }
}