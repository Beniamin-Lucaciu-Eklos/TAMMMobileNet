using RETIAMM.Contracts;
using RETIAMM.Contracts.Events;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace RETIAMM.Common.IValue
{
    public class ValueInfo<TValue> : ObservableValue<TValue>, IValueInfo<TValue>
    {
        public WeakActionEventBase<IValueInfoValidationStatus> Validated { get; set; }

        public ValueInfo(IValueInfoValidationContext parent, string propertyName)
            : this(parent, propertyName, true, null)
        {
        }

        public ValueInfo(IValueInfoValidationContext parent, string propertyName, bool validationEnabled,
                            Func<ValueInfo<TValue>, IValueInfoBehavior> getBehavior)
            : base(propertyName)
        {
            using (MaskChanges())
            {
                Parent = ValidationContext = parent;

                if (getBehavior != null)
                    _behavior = getBehavior(this);

                if (_behavior == null)
                    _behavior = new FoolValueInfoBehavior(this);

                _behavior.SetAsChanged();

                Initialize();

                ValidationEnabled = validationEnabled;
            }
        }

        public virtual void Initialize()
        {
            ErrorToolTipPlacementMode = System.Windows.Controls.Primitives.PlacementMode.Left;
            Validated = new WeakActionEvent<IValueInfoValidationStatus>();
            Invalidate();
        }

        public IValueInfoValidationContext Parent { get; private set; }

        public IValueInfoValidationContext ValidationContext { get; private set; }

        public void SetValidationContext(IValueInfoValidationContext validationContext)
        {
            ValidationContext = validationContext;
        }

        private static readonly ValueInfoPropertyChangedEventArgs ValidationValueArgs = ValueInfoPropertyChangedEventArgs.Create<ValueInfo<TValue>>(x => x.Value, true);
        public override TValue Value
        {
            [DebuggerStepThrough]
            get { return base.Value; }
            set { SetValueCore(value, null, true, Behavior); }
        }

        object IValueInfo.Value
        {
            get { return Value; }
            set { Value = (TValue)value; }
        }

        public UnitMeasures UnitMeasure { get; set; }

        public DateTime? Timestamp { get; set; }

        public override void AcceptChanges()
        {
            base.AcceptChanges();
        }

        private bool _validationEnabled;
        public bool ValidationEnabled
        {
            get { return _validationEnabled; }
            set
            {
                if (_validationEnabled != value)
                {
                    _validationEnabled = value;
                    OnPropertyChanged(() => ValidationEnabled);
                }
            }
        }

        private string _brokenDescription;
        public string BrokenDescription
        {
            get { return _brokenDescription; }
            set
            {
                if (_brokenDescription != value)
                {
                    _brokenDescription = value;
                    OnPropertyChanged(() => BrokenDescription);
                }
            }
        }

        private static readonly ValueInfoPropertyChangedEventArgs ValueExceptionArgs = ValueInfoPropertyChangedEventArgs.Create<ValueInfo<TValue>>(x => x.ValueException);
        private ValueExceptionBase _valueException;
        public virtual ValueExceptionBase ValueException
        {
            get { return _valueException; }
            set
            {
                if (_valueException != value)
                {
                    _valueException = value;
                    OnPropertyChanged(this, ValueExceptionArgs);
                }
            }
        }

        private bool _isValid;
        public virtual bool IsValid
        {
            get { return _isValid; }
            private set
            {
                if (_isValid != value)
                {
                    _isValid = value;
                    OnPropertyChanged(() => IsValid);
                }
            }
        }

        private static readonly ValueInfoPropertyChangedEventArgs IsExpectedArgs = ValueInfoPropertyChangedEventArgs.Create<ValueInfo<TValue>>(x => x.IsExpected);
        private bool _isExpected;
        public virtual bool IsExpected
        {
            get { return _isExpected; }
            set
            {
                if (_isExpected != value)
                {
                    _isExpected = value;
                    OnPropertyChanged(this, IsExpectedArgs);
                }
            }
        }

        public virtual bool IsValidAndExpected { get { return IsValid & IsExpected; } }

        private ValueInfoValidationResults _validationResults;
        public ValueInfoValidationResults ValidationResults
        {
            get { return _validationResults; }
            private set
            {
                if (_validationResults != value)
                {
                    _validationResults = value;
                    OnPropertyChanged(() => ValidationResults);
                }
            }
        }

        private IValueInfoBehavior _behavior;
        public IValueInfoBehavior Behavior
        {
            get { return _behavior; }
            set
            {
                if (_behavior != value)
                {
                    _behavior = value;
                    OnPropertyChanged(() => Behavior);
                }
            }
        }

        private int _maxLength;
        public int MaxLength
        {
            get { return _maxLength; }
            set
            {
                if (_maxLength != value)
                {
                    _maxLength = value;
                    OnPropertyChanged(() => MaxLength);
                }
            }
        }

        private int _minIntValue;
        public int MinIntValue
        {
            get { return _minIntValue; }
            set
            {
                if (_minIntValue != value)
                {
                    _minIntValue = value;
                    OnPropertyChanged(() => MinIntValue);
                }
            }
        }

        private int _maxIntValue;
        public int MaxIntValue
        {
            get { return _maxIntValue; }
            set
            {
                if (_maxIntValue != value)
                {
                    _maxIntValue = value;
                    OnPropertyChanged(() => MaxIntValue);
                }
            }
        }

        private IValueInfoInputType _inputType;
        public IValueInfoInputType InputType
        {
            get { return _inputType; }
            set
            {
                if (_inputType != value)
                {
                    _inputType = value;
                    OnPropertyChanged(() => InputType);
                }
            }
        }

        public void SetValueExceptionIfNeeded(ValueExceptionBase valueException)
        {
            if (valueException != null)
                SetValueCore(Value, valueException, true, Behavior);
        }

        public void SetValue(TValue value)
        {
            SetValueCore(value, null, true, Behavior);
        }

        public void SetValue(TValue value, ValueExceptionBase valueException)
        {
            SetValueCore(value, valueException, true, Behavior);
        }

        public void SetValue(TValue value, ValueExceptionBase valueException, bool isExpected)
        {
            SetValueCore(value, valueException, isExpected, Behavior);
        }

        protected virtual void SetValueCore(TValue value, ValueExceptionBase valueException, bool isExpected, IValueInfoBehavior behavior)
        {
            if (IsChanged
                || ValueException != valueException
                || IsExpected != isExpected
            )
            {
                using (MaskChanges())
                {
                    base.Value = value;
                    AcknowledgeValidation(valueException, isExpected, behavior);
                }

                OnPropertyChanged(this, ValidationValueArgs);
            }
        }

        protected virtual void AcquireValidation(ValueExceptionBase valueException, IValueInfoBehavior behavior)
        {
            using (MaskChanges())
            {
                AcknowledgeValidation(valueException, IsExpected, behavior);
            }

            Behavior.Update();

            if (ValidationEnabled)
            {
                OnValidation(this);
            }
        }

        private void AcknowledgeValidation(ValueExceptionBase valueException, bool isExpected, IValueInfoBehavior behavior)
        {
            ValueException = valueException;
            BrokenDescription = valueException.With(x => x.Message);
            IsExpected = isExpected;

            if (valueException == null)
                ValidationResults = ValueInfoValidationResults.Success;
            else if (valueException is WarningValueException)
                ValidationResults = ValueInfoValidationResults.Warning;
            else
                ValidationResults = ValueInfoValidationResults.Critical;

            IsValid = ValidationResults != ValueInfoValidationResults.Critical;

            ValidationValueArgs.NeedsValidation = IsValid;
            Behavior.SetValuesFrom(behavior);
        }

        public void Invalidate()
        {
            Invalidate(IValueConstants.DefaultException);
        }

        public void Invalidate(ValueExceptionBase valueException)
        {
            SetValueCore(default(TValue), valueException, false, Behavior);
        }

        protected override void OnPropertyChanged(object sender, ValueInfoPropertyChangedEventArgs e)
        {
            if (!MaskedChanges)
            {
                if (e.PropertyName == ValueArgs.PropertyName
                    || e.PropertyName == ValueExceptionArgs.PropertyName
                    || e.PropertyName == IsExpectedArgs.PropertyName)
                {
                    if (ValidationEnabled)
                    {
                        if (e.NeedsValidation && ValidationContext != null)
                        {
                            using (MaskChanges())
                            {
                                ValidationContext.Validate(PropertyName, this);
                            }
                        }

                        OnValidation(this);
                    }

                    Behavior.SetAsChanged();
                    base.OnPropertyChanged(this, e);
                    OnValueChanged(this, e);
                }
                else
                {
                    base.OnPropertyChanged(this, e);
                }
            }
        }

        protected override void OnValueChanged(object sender, EventArgs e)
        {
            if (Behavior.IsChanged)
            {
                Behavior.Update();
                Behavior.AcceptChanges();
            }

            base.OnValueChanged(sender, e);

            if (ValidationContext != null)
                ValidationContext.SetAsChanged();
        }

        public IValueInfo GetValuesFrom(IValueInfo other)
        {
            if (other != null && other != this)
            {
                SetValueCore((TValue)other.Value, other.ValueException, other.IsExpected, other.Behavior);
                UnitMeasure = other.UnitMeasure;
                Timestamp = other.Timestamp;
            }

            return this;
        }

        public IValueInfo<TValue> GetValuesFrom(IValueInfo<TValue> other)
        {
            return GetValuesFrom(other, other.IsExpected);
        }

        public IValueInfo<TValue> GetValuesFrom(IValueInfo<TValue> other, bool isExpectedOverride)
        {
            if (other != null && other != this)
            {
                SetValueCore(other.Value, other.ValueException, isExpectedOverride, other.Behavior);
                UnitMeasure = other.UnitMeasure;
                Timestamp = other.Timestamp;
            }

            return this;
        }

        public void SetValuesFromRule(IValueInfoRule rule)
        {
            if (rule != null)
            {
                switch (rule.LastResults)
                {
                    case ValueInfoValidationResults.Critical:
                        AcquireValidation(new CriticalValueException(rule.BrokenDescription), rule.Behavior);
                        break;

                    case ValueInfoValidationResults.Warning:
                        AcquireValidation(new WarningValueException(rule.BrokenDescription), rule.Behavior);
                        break;

                    default:
                        AcquireValidation(null, rule.Behavior);
                        break;
                }
            }
            else
            {
                Behavior.SetValuesFrom(new FoolValueInfoBehavior(this));
            }
        }

        protected virtual void OnValidation(IValueInfoValidationStatus status)
        {
            if (!MaskedChanges)
            {
                WeakActionEventBase<IValueInfoValidationStatus> handler = Validated;
                if (handler != null)
                    handler.Invoke(status);
            }
        }

        protected virtual string GetSummaryErrorMessage(IEnumerable<IValueInfoRule> rules)
        {
            string message;

            if (rules.Count() > 0)
            {
                StringBuilder sbMessage = new StringBuilder();
                foreach (IValueInfoRule rule in rules)
                {
                    sbMessage.AppendLine(rule.BrokenDescription);
                }
                message = sbMessage.ToString();
            }
            else
                message = string.Empty;

            return message.Trim();
        }

        private System.Windows.Controls.Primitives.PlacementMode _errorToolTipPlacementMode;
        public System.Windows.Controls.Primitives.PlacementMode ErrorToolTipPlacementMode
        {
            get { return _errorToolTipPlacementMode; }
            set { _errorToolTipPlacementMode = value; OnPropertyChanged(() => ErrorToolTipPlacementMode); }
        }

        public ValueInfo<TValue> UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode errorToolTipPlacementMode)
        {
            ErrorToolTipPlacementMode = errorToolTipPlacementMode;
            return this;
        }

        public override string ToString()
        {
            return string.Format("{0}, Ex:{1}, Valid:{2}, Expected:{3}, Results:{4}", base.ToString(), ValueException, IsValid, IsExpected, ValidationResults);
        }
    }
}
