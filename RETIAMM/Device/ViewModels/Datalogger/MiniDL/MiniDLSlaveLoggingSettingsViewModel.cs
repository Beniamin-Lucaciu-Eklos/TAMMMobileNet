using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using System;
using System.Linq;
using RETIAMM.Common.Events;
using System.Collections.Generic;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLSlaveLoggingSettingsViewModel : RETIAMMViewModelBase
    {
        private IDeviceValue<MiniDLSlaveLoggingSettings> _slaveLoggingSettings;
        private string _cannotDefineLogParameterAfterUndefinedParameterErrorMessage;
        private string _cannotDefineTheSameLogParameterMoreThanOneTimeErrorMessage;
        private ParametersConsistency _parametersConsistency;
        private IDeviceModel _deviceModel;

        public MiniDLSlaveLoggingSettingsViewModel(DeviceActivityWriteBaseViewModel parent, string propertyName, IDeviceModel model)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                _deviceModel = model;
                Initialize();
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
            MaxNumberOfLogRecords = new RETIAMMValueInfo<ushort?>(this, "MaxNumberOfLogRecords");
            IsLogActive = new RETIAMMValueInfo<bool>(this, "IsLogActive");
            IsLogActive.ValueChanged += new EventHandler<EventArgs>(IsLogActive_ValueChanged).MakeWeak(eh => IsLogActive.ValueChanged -= eh);

            LogRateFrequency = new RETIAMMValueInfo<ushort?>(this, FormatValidationPropertyWithParentPropertyName("LogRateFrequency"));
            LogRateFrequencyValidator = new IntRangeValidator { MinValue = 1, MaxValue = 43200 };

            SelectedLoggingType = new RETIAMMValueInfo<KVPair<MiniDLLoggingTypes, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggingType"));
            SelectedLoggingStrategy = new RETIAMMValueInfo<KVPair<MiniDLLoggingStrategies, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggingStrategy"));

            SelectedLoggerParameter1 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter1"));
            SelectedLoggerParameter2 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter2"));
            SelectedLoggerParameter3 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter3"));
            SelectedLoggerParameter4 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter4"));
            SelectedLoggerParameter5 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter5"));
            SelectedLoggerParameter6 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter6"));
            SelectedLoggerParameter7 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter7"));
            SelectedLoggerParameter8 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter8"));
            SelectedLoggerParameter9 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter9"));
            SelectedLoggerParameter10 = new RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedLoggerParameter10"));

            _parametersConsistency = new ParametersConsistency(() => MaskedChanges,
                                                                SelectedLoggerParameter1, SelectedLoggerParameter2,
                                                                SelectedLoggerParameter3, SelectedLoggerParameter4,
                                                                SelectedLoggerParameter5, SelectedLoggerParameter6,
                                                                SelectedLoggerParameter7, SelectedLoggerParameter8,
                                                                SelectedLoggerParameter9, SelectedLoggerParameter10
                                                                );

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            _cannotDefineLogParameterAfterUndefinedParameterErrorMessage = ResourcesHelper.FindResourceString("CannotDefineLogParameterAfterUndefinedParameterErrorMessage");
            _cannotDefineTheSameLogParameterMoreThanOneTimeErrorMessage = ResourcesHelper.FindResourceString("CannotDefineTheSameLogParameterMoreThanOneTimeErrorMessage");

            LoggingTypes = ObservableCollectionsHelper.UIMiniDLLoggingTypes();
            LoggingStrategies = ObservableCollectionsHelper.UIMiniDLLoggingStrategies();
            LogParametersValues = ObservableCollectionsHelper.UIMiniDLLogParametersValues();
        }

        public void SetupValidations(RETIAMMViewModelBase context, IDeviceValue<MiniDLSlaveLoggingSettings> slaveLoggingSettings)
        {
            this.AddValidationForMaxNumberOfLogRecords(context, MaxNumberOfLogRecords);

            this.AddValidationForLogRateFrequency(context, LogRateFrequency, IsLogActive, slaveLoggingSettings);

            this.AddValidationForSelectedLoggingType(context, SelectedLoggingType, IsLogActive, slaveLoggingSettings);

            Func<bool> isLoggingTypeMismatch = () =>
            {
                bool isMismatch = false;
                if (_slaveLoggingSettings.IsValid)
                    isMismatch = SelectedLoggingType.Value.With(x => x.Key) != _slaveLoggingSettings.Value.With(z => z.Type);
                return isMismatch;
            };

            context.AddValidationForFatal(() => _parametersConsistency.Parameters.ElementAt(0))
                   .WhenNot(() => _parametersConsistency.AnyParameterConfigured())
                   .ExceptWhenNot(() => IsLogActive.Value);

            for (int i = 0; i < _parametersConsistency.Parameters.Count(); i++)
            {
                var parameter = _parametersConsistency.Parameters.ElementAt(i);
                SetupValidationsForParameter(parameter, i, isLoggingTypeMismatch, context);
            }
        }

        private void SetupValidationsForParameter(RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> parameter,
                                                    int parameterIndex, Func<bool> isLoggingTypeMismatch, RETIAMMViewModelBase context)
        {
            parameter.SetValidationContext(context);

            context.AddValidationForFatal(() => parameter)
                   .When(() => parameter.Value == null)
                   .ExceptWhenNot(() => IsLogActive.Value);

            context.AddValidationForFatal(() => parameter)
                   .WhenNot(() => _parametersConsistency.IsConsistent(parameter))
                   .ExceptWhenNot(() => IsLogActive.Value)
                   .UseBrokenDescription(_cannotDefineLogParameterAfterUndefinedParameterErrorMessage);

            context.AddValidationForFatal(() => parameter)
                   .When(() => _parametersConsistency.IsRepeated(parameter))
                   .ExceptWhenNot(() => IsLogActive.Value)
                   .UseBrokenDescription(_cannotDefineTheSameLogParameterMoreThanOneTimeErrorMessage);

            context.AddValidationForMismatch(() => parameter)
                   .When(() =>
                   {
                       bool isMismatch = false;
                       if (!isLoggingTypeMismatch() && _slaveLoggingSettings.IsValid)
                           isMismatch = parameter.Value.With(x => x.Key) != _slaveLoggingSettings.Value.With(y => y.Parameters.ElementAt(parameterIndex));
                       return isMismatch;
                   })
                   .ExceptWhenNot(() => IsLogActive.Value);
        }

        public void Bind(IDeviceValue<MiniDLSlaveLoggingSettings> slaveLoggingSettings)
        {
            _slaveLoggingSettings = slaveLoggingSettings;

            base.Bind();

            using (MaskChanges())
            {
                IsLogActive.SetValue(_slaveLoggingSettings.Value == null ? true : _slaveLoggingSettings.Value.IsActive);

                MaxNumberOfLogRecords.SetValue(_slaveLoggingSettings.Value.With(x => x.MaxNumberOfRecords));

                LogRateFrequency.SetValue(_slaveLoggingSettings.Value.With(x => x.Rate));

                SelectedLoggingType.SetValue(LoggingTypes.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Type)));
                SelectedLoggingStrategy.SetValue(LoggingStrategies.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Strategy)));

                SelectedLoggerParameter1.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter1)));
                SelectedLoggerParameter2.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter2)));
                SelectedLoggerParameter3.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter3)));
                SelectedLoggerParameter4.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter4)));
                SelectedLoggerParameter5.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter5)));
                SelectedLoggerParameter6.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter6)));
                SelectedLoggerParameter7.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter7)));
                SelectedLoggerParameter8.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter8)));
                SelectedLoggerParameter9.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter9)));
                SelectedLoggerParameter10.SetValue(LogParametersValues.FirstOrDefault(x => x.Key == _slaveLoggingSettings.Value.With(y => y.Parameters.Parameter10)));
            }

            ValidateAll();
        }

        private void ValidateAll()
        {
            MaxNumberOfLogRecords.ValidationContext.Validate(MaxNumberOfLogRecords.PropertyName, MaxNumberOfLogRecords);
            LogRateFrequency.ValidationContext.Validate(LogRateFrequency.PropertyName, LogRateFrequency);
            SelectedLoggingType.ValidationContext.Validate(SelectedLoggingType.PropertyName, SelectedLoggingType);
            SelectedLoggingStrategy.ValidationContext.Validate(SelectedLoggingStrategy.PropertyName, SelectedLoggingStrategy);
            _parametersConsistency.Validate();
        }

        private void IsLogActive_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!MaskedChanges)
                    ValidateAll();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void SetAllPArametersUndefined()
        {
            _parametersConsistency.Parameters.Each(x => x.SetValue(LogParametersValues.First(y => y.Key == MiniDLLogParametersValues.Undefined)));
        }

        public MiniDLSlaveLoggingSettings GetContent()
        {
            MiniDLSlaveLoggingSettings content = new MiniDLSlaveLoggingSettings(_slaveLoggingSettings.Value.Slave);

            content.IsActive = IsLogActive.Value;
            content.MaxNumberOfRecords = MaxNumberOfLogRecords.Value ?? 0;
            content.Rate = LogRateFrequency.Value.Value;
            content.Type = SelectedLoggingType.Value.Key;
            content.Strategy = SelectedLoggingStrategy.Value.Key;
            content.Parameters.Parameter1 = SelectedLoggerParameter1.Value.Key;
            content.Parameters.Parameter2 = SelectedLoggerParameter2.Value.Key;
            content.Parameters.Parameter3 = SelectedLoggerParameter3.Value.Key;
            content.Parameters.Parameter4 = SelectedLoggerParameter4.Value.Key;
            content.Parameters.Parameter5 = SelectedLoggerParameter5.Value.Key;
            content.Parameters.Parameter6 = SelectedLoggerParameter6.Value.Key;
            content.Parameters.Parameter7 = SelectedLoggerParameter7.Value.Key;
            content.Parameters.Parameter8 = SelectedLoggerParameter8.Value.Key;
            content.Parameters.Parameter9 = SelectedLoggerParameter9.Value.Key;
            content.Parameters.Parameter10 = SelectedLoggerParameter10.Value.Key;

            return content;
        }

        public RETIAMMValueInfo<bool> IsLogActive { get; protected set; }

        public RETIAMMValueInfo<ushort?> MaxNumberOfLogRecords { get; protected set; }

        public RETIAMMValueInfo<ushort?> LogRateFrequency { get; protected set; }

        public IntRangeValidator LogRateFrequencyValidator { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLLoggingTypes, string>> LoggingTypes { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLoggingTypes, string>> SelectedLoggingType { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLLoggingStrategies, string>> LoggingStrategies { get; protected set; }
        public RETIAMMValueInfo<KVPair<MiniDLLoggingStrategies, string>> SelectedLoggingStrategy { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLLogParametersValues, string>> LogParametersValues { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter1 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter2 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter3 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter4 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter5 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter6 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter7 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter8 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter9 { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> SelectedLoggerParameter10 { get; protected set; }

        protected class ParametersConsistency
        {
            private List<RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>> _parameters;
            private List<bool> _validities;
            private List<bool> _repeated;
            private bool _localMaskedChanges;
            private Func<bool> _hostMaskedChanges;

            public ParametersConsistency(Func<bool> maskedChanges, params RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>[] parameters)
            {
                _hostMaskedChanges = maskedChanges;

                _parameters = new List<RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>>(parameters);
                _parameters.Each(x => x.ValueChanged += (s, e) => Validate());

                _validities = new List<bool>(_parameters.Count);
                _parameters.Each(x => _validities.Add(true));

                _repeated = CreateRepeatedList(_parameters);
            }

            public void Validate()
            {
                if (_localMaskedChanges || _hostMaskedChanges())
                    return;

                _localMaskedChanges = true;
                try
                {
                    CheckValidities();
                    CheckRepetitions();

                    foreach (var parameter in _parameters)
                    {
                        parameter.ValidationContext.Validate(parameter.PropertyName, parameter);
                    }
                }
                finally
                {
                    _localMaskedChanges = false;
                }
            }

            private void CheckValidities()
            {
                bool undefinedEncountered = false;

                for (int i = 0; i < _parameters.Count; i++)
                {
                    if (!undefinedEncountered)
                    {
                        _validities[i] = true;
                        undefinedEncountered = _parameters[i].Value == null || _parameters[i].Value.Key == MiniDLLogParametersValues.Undefined;
                    }
                    else
                        _validities[i] = _parameters[i].Value != null && _parameters[i].Value.Key == MiniDLLogParametersValues.Undefined;
                }
            }

            private void CheckRepetitions()
            {
                _repeated = CreateRepeatedList(_parameters);

                var grpDefinedParameters = _parameters.Where(x => x.Value != null && x.Value.Key != MiniDLLogParametersValues.Undefined)
                                            .GroupBy(p => p.Value, p => p);

                foreach (var grpRelevantDefinedParameter in grpDefinedParameters.Where(x => x.Count() > 1))
                {
                    foreach (var parameter in grpRelevantDefinedParameter)
                    {
                        int index = _parameters.IndexOf(parameter);
                        _repeated[index] = true;
                    }
                }
            }

            public bool IsConsistent(RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> parameter)
            {
                int index = _parameters.IndexOf(parameter);
                return _validities[index];
            }

            public bool IsRepeated(RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>> parameter)
            {
                int index = _parameters.IndexOf(parameter);
                return _repeated[index];
            }

            public bool AnyParameterConfigured()
            {
                return _parameters.Any(x => x.Value.With(y => y.Key != MiniDLLogParametersValues.Undefined));
            }

            public IEnumerable<RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>> Parameters
            {
                get { return _parameters; }
            }

            private List<bool> CreateRepeatedList(List<RETIAMMValueInfo<KVPair<MiniDLLogParametersValues, string>>> parameters)
            {
                List<bool> repeated = new List<bool>(parameters.Count);
                parameters.Each(x => repeated.Add(false));
                return repeated;
            }
        }
    }
}