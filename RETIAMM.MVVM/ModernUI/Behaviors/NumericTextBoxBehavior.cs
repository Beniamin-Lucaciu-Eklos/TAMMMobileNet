using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Interactivity;
using System.Windows.Controls;
using System.Windows;
using System.Text.RegularExpressions;
using System.Windows.Input;
using System.Windows.Data;
using System.Globalization;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public class NumericOnlyValidator : StringValidatorBase
    {
        public bool AllowDecimals { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }

        public override bool IsValid(string value)
        {
            Regex regexNumeric;

            if (AllowDecimals)
                regexNumeric = new Regex(@"^([-+]?)(\d*)([,.]?)(\d*)$");
            else
                regexNumeric = new Regex(@"^([-+]?)(\d*)$");

            bool isValid = IsWithinAllowedChars(value) && regexNumeric.IsMatch(value);

            if (isValid)
            {
                decimal dValue = 0;
                isValid &= decimal.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.CurrentUICulture, out dValue);

                isValid &= MinValue != null ? dValue >= MinValue.Value : true;
                isValid &= MaxValue != null ? dValue <= MaxValue.Value : true;
            }

            return isValid;
        }
    }

    public class UShortValidator : StringValidatorBase
    {
        public override bool IsValid(string value)
        {
            ushort ushortValue;
            bool isValid = !string.IsNullOrWhiteSpace(value)
                            && IsWithinAllowedChars(value)
                            && ushort.TryParse(value, out ushortValue);

            return isValid;
        }
    }

    public class IntRangeValidator : StringValidatorBase
    {
        public int MinValue { get; set; }
        public int MaxValue { get; set; }

        public bool AllowedPositiveNegativeSign { get; set; }

        public override bool IsValid(string value)
        {
            bool isValid = !string.IsNullOrWhiteSpace(value)
                            && IsWithinAllowedChars(value);

            bool isAllowedPositiveNegativeSign = AllowedPositiveNegativeSign &&
                                        (value == CultureInfo.CurrentCulture.NumberFormat.NegativeSign
                                        || value == CultureInfo.CurrentCulture.NumberFormat.PositiveSign);

            if (isValid && !isAllowedPositiveNegativeSign)
            {
                int parsedValue;
                isValid &= int.TryParse(value, out parsedValue)
                    && (parsedValue >= MinValue && parsedValue <= MaxValue);
            }

            return isValid;
        }
    }

    public class FloatValidator : StringValidatorBase
    {
        public float? MinValue { get; set; }
        public float? MaxValue { get; set; }

        public override bool IsValid(string value)
        {
            Regex regexNumeric = new Regex(@"^([-+]?)(\d*)([,.]?)(\d*)$");

            bool isValid = IsWithinAllowedChars(value) && regexNumeric.IsMatch(value);

            if (isValid && value != "-" && value != "+")
            {
                float dValue = 0;
                isValid &= float.TryParse(value, NumberStyles.AllowDecimalPoint | NumberStyles.AllowLeadingSign, CultureInfo.CurrentUICulture, out dValue);

                isValid &= MinValue != null ? dValue >= MinValue.Value : true;
                isValid &= MaxValue != null ? dValue <= MaxValue.Value : true;
            }

            return isValid;
        }
    }

    public class LongValidator : StringValidatorBase
    {
        public override bool IsValid(string value)
        {
            long dbValue;
            bool isValid = !string.IsNullOrWhiteSpace(value)
                            && IsWithinAllowedChars(value)
                            && long.TryParse(value, out dbValue);

            return isValid;
        }
    }

    public class IPAddressValidator : StringValidatorBase
    {
        public override bool IsValid(string value)
        {
            Regex regexIpAddress = new Regex(@"^([01]?\d\d?|2[0-4]\d|25[0-5])\."
                + @"([01]?\d\d?|2[0-4]\d|25[0-5])\."
                + @"([01]?\d\d?|2[0-4]\d|25[0-5])\."
                + @"([01]?\d\d?|2[0-4]\d|25[0-5])$");

            bool isValid = !string.IsNullOrWhiteSpace(value)
                && regexIpAddress.IsMatch(value);

            return isValid;
        }
    }

    public class DigitOrDotValidator : StringValidatorBase
    {
        public override bool IsValid(string value)
        {
            Regex regexDigitOrDot = new Regex(@"\d|\.");

            bool isValid = !string.IsNullOrWhiteSpace(value)
                && regexDigitOrDot.IsMatch(value);
            return isValid;
        }
    }

    public class TelephoneNumberValidator : StringValidatorBase
    {
        public bool AllowLeadingPlusSign { get; set; }

        public override bool IsValid(string value)
        {
            Regex regexNumeric = new Regex(string.Format(@"^{0}(\d*)$", AllowLeadingPlusSign ? @"(\+?)" : null));
            bool isValid = regexNumeric.IsMatch(value);
            return isValid;
        }
    }

    public class NumericTextBoxBehavior : Behavior<TextBox>
    {
        public StringValidatorBase Validator
        {
            get { return (StringValidatorBase)GetValue(ValidatorProperty); }
            set { SetValue(ValidatorProperty, value); }
        }

        public static readonly DependencyProperty ValidatorProperty =
            DependencyProperty.Register("Validator", typeof(StringValidatorBase), typeof(NumericTextBoxBehavior), new UIPropertyMetadata(new NumericOnlyValidator()));

        protected override void OnAttached()
        {
            base.OnAttached();
            AssociatedObject.PreviewTextInput += AssociatedObject_PreviewTextInput;
            AssociatedObject.TextChanged += new TextChangedEventHandler(AssociatedObject_TextChanged);
            DataObject.AddPastingHandler(AssociatedObject, OnClipboardPaste);
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PreviewTextInput -= AssociatedObject_PreviewTextInput;
            AssociatedObject.TextChanged -= new TextChangedEventHandler(AssociatedObject_TextChanged);
            DataObject.RemovePastingHandler(AssociatedObject, OnClipboardPaste);
            base.OnDetaching();
        }

        private void AssociatedObject_TextChanged(object sender, TextChangedEventArgs e)
        {
            bool isOriginalContentValid = ValidateContent(AssociatedObject.Text);
            if (!isOriginalContentValid)
            {
                AssociatedObject.Text = null;

                BindingExpression binding = AssociatedObject.GetBindingExpression(TextBox.TextProperty);
                if (binding != null)
                    binding.UpdateSource();
            }
        }

        private void AssociatedObject_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            bool isUserOverWritingText = this.AssociatedObject.SelectionStart == 0 && this.AssociatedObject.SelectionLength == this.AssociatedObject.Text.Length;
            if (!isUserOverWritingText)
            {
                e.Handled = !Validate(e.Text);
            }
        }

        private void OnClipboardPaste(object sender, DataObjectPastingEventArgs e)
        {
            string text = e.SourceDataObject.GetData(e.FormatToApply) as string;

            if (!string.IsNullOrEmpty(text) && !Validate(text))
                e.CancelCommand();
        }

        private bool Validate(string insertingText)
        {
            int index = this.AssociatedObject.Text.Length >= this.AssociatedObject.CaretIndex ? this.AssociatedObject.CaretIndex : this.AssociatedObject.Text.Length;
            string testString = insertingText;
            if (index > 0)
                testString = this.AssociatedObject.Text.Insert(index, insertingText);

            bool isValid = ValidateContent(testString);
            return isValid;
        }

        private bool ValidateContent(string testString)
        {
            bool isValid = Validator.IsValid(testString);
            return isValid;
        }
    }

    public class IpAddressTextBoxBehavior : Behavior<TextBox>
    {
        private readonly DigitOrDotValidator _digitOrDotValidator;
        private readonly IPAddressValidator _ipAddressValidator;

        public IpAddressTextBoxBehavior() : base()
        {
            _digitOrDotValidator = new DigitOrDotValidator();
            _ipAddressValidator = new IPAddressValidator();
        }

        protected override void OnAttached()
        {
            base.OnAttached();

            AssociatedObject.PreviewTextInput += AssociatedObject_PreviewTextInput;
            AssociatedObject.LostFocus += new RoutedEventHandler(AssociatedObject_LostFocus);
            DataObject.AddPastingHandler(AssociatedObject, OnClipboardPaste);
        }

        protected override void OnDetaching()
        {
            AssociatedObject.PreviewTextInput -= AssociatedObject_PreviewTextInput;
            AssociatedObject.LostFocus -= new RoutedEventHandler(AssociatedObject_LostFocus);
            DataObject.RemovePastingHandler(AssociatedObject, OnClipboardPaste);
            base.OnDetaching();
        }

        private void AssociatedObject_LostFocus(object sender, RoutedEventArgs e)
        {
            bool isOriginalContentValid = Validate(AssociatedObject.Text, _ipAddressValidator);
            if (!isOriginalContentValid)
            {
                AssociatedObject.Text = null;

                BindingExpression binding = AssociatedObject.GetBindingExpression(TextBox.TextProperty);
                if (binding != null)
                    binding.UpdateSource();
            }
        }

        private void AssociatedObject_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !Validate(e.Text, _digitOrDotValidator);
        }

        private void OnClipboardPaste(object sender, DataObjectPastingEventArgs e)
        {
            string text = e.SourceDataObject.GetData(e.FormatToApply) as string;

            if (!string.IsNullOrEmpty(text) && !Validate(text, _ipAddressValidator))
                e.CancelCommand();
        }

        private bool Validate(string insertingText, StringValidatorBase validator)
        {
            bool isValid = validator.IsValid(insertingText);
            return isValid;
        }
    }
}