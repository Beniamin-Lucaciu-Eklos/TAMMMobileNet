using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Collections.Generic;
using RETIAMM.Common.Extensions;
using System.Globalization;
using System.Linq;

namespace RETIAMM.CustomUI
{
    public enum TimeFrequencyPickerDisplayMode
    {
        Default,
        HoursMinutes,
        MinutesSeconds,
    }

    [TemplatePart(Name = "PART_Hours", Type = typeof(TextBox)),
    TemplatePart(Name = "PART_Minutes", Type = typeof(TextBox)),
    TemplatePart(Name = "PART_Seconds", Type = typeof(TextBox))]
    public class TimeFrequencyPicker : Control
    {
        private const int MaxHours = 99;
        private const int MaxMinutes = 59;
        private const int MaxSeconds = 59;

        private static readonly TimeSpan MinTime = TimeSpan.Zero;
        private static readonly TimeSpan MaxTime = new TimeSpan(MaxHours, MaxMinutes, MaxSeconds);

        private List<TextBox> textBoxes = new List<TextBox>();
        private TextBox _txtHours, _txtMinutes, _txtSeconds;
        private int previousCaretIndex = -1;
        private TextBox _lastFocusedBox;

        public TimeFrequencyPicker()
        {
        }

        static TimeFrequencyPicker()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TimeFrequencyPicker), new FrameworkPropertyMetadata(typeof(TimeFrequencyPicker)));
        }

        public override void OnApplyTemplate()
        {
            _txtHours = GetTemplateChild("PART_Hours") as TextBox;
            _txtHours.PreviewKeyDown += HandlePreviewKeyDown;
            _txtHours.KeyUp += HoursKeyUp;
            _txtHours.GotFocus += HandleTextBoxGotFocus;
            _txtHours.LostFocus += HandleTextBoxLostFocus;

            _txtMinutes = GetTemplateChild("PART_Minutes") as TextBox;
            _txtMinutes.PreviewKeyDown += HandlePreviewKeyDown;
            _txtMinutes.KeyUp += HandleMinutesKeyUp;
            _txtMinutes.GotFocus += HandleTextBoxGotFocus;
            _txtMinutes.LostFocus += HandleTextBoxLostFocus;

            _txtSeconds = GetTemplateChild("PART_Seconds") as TextBox;
            if (_txtSeconds == null)
            {
                _txtSeconds = new TextBox();
                _txtSeconds.Visibility = Visibility.Collapsed;
            }
            _txtSeconds.PreviewKeyDown += HandlePreviewKeyDown;
            _txtSeconds.KeyUp += HandleSecondsKeyUp;
            _txtSeconds.GotFocus += HandleTextBoxGotFocus;
            _txtSeconds.LostFocus += HandleTextBoxLostFocus;

            textBoxes.Add(_txtHours);
            textBoxes.Add(_txtMinutes);
            textBoxes.Add(_txtSeconds);

            this.GotFocus += HandleUserControlGotFocus;
            this.LostFocus += HandleUserControlLostFocus;
        }

        public TimeSpan? SelectedTime
        {
            get { return (TimeSpan?)GetValue(SelectedTimeProperty); }
            set { SetValue(SelectedTimeProperty, value); }
        }

        public static readonly DependencyProperty SelectedTimeProperty = DependencyProperty.Register("SelectedTime",
                                                    typeof(TimeSpan?), typeof(TimeFrequencyPicker), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedTimePropertyChanged));

        public string SelectedHours
        {
            get { return (string)GetValue(SelectedHoursProperty); }
            set { SetValue(SelectedHoursProperty, value); }
        }

        public static readonly DependencyProperty SelectedHoursProperty = DependencyProperty.Register("SelectedHours",
                                                    typeof(string), typeof(TimeFrequencyPicker), new UIPropertyMetadata(null, OnUIChanged));

        public string SelectedMinutes
        {
            get { return (string)GetValue(SelectedMinutesProperty); }
            set { SetValue(SelectedMinutesProperty, value); }
        }

        public static readonly DependencyProperty SelectedMinutesProperty = DependencyProperty.Register("SelectedMinutes",
                                                        typeof(string), typeof(TimeFrequencyPicker), new UIPropertyMetadata(null, OnUIChanged));

        public string SelectedSeconds
        {
            get { return (string)GetValue(SelectedSecondsProperty); }
            set { SetValue(SelectedSecondsProperty, value); }
        }

        public static readonly DependencyProperty SelectedSecondsProperty = DependencyProperty.Register("SelectedSeconds",
                                                        typeof(string), typeof(TimeFrequencyPicker), new UIPropertyMetadata(null, OnUIChanged));

        public TimeFrequencyPickerDisplayMode DisplayMode
        {
            get { return (TimeFrequencyPickerDisplayMode)GetValue(DisplayModeProperty); }
            set
            {
                _lastFocusedBox = null;
                SetValue(DisplayModeProperty, value);
            }
        }

        public static readonly DependencyProperty DisplayModeProperty =
            DependencyProperty.Register("DisplayMode", typeof(TimeFrequencyPickerDisplayMode), typeof(TimeFrequencyPicker), new UIPropertyMetadata(TimeFrequencyPickerDisplayMode.Default));

        private static void OnSelectedTimePropertyChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!TimeFrequencyPicker._suspended)
            {
                TimeFrequencyPicker timePicker = (TimeFrequencyPicker)sender;
                using (timePicker.Suspend())
                {
                    TimeSpan? newTime = e.NewValue as TimeSpan?;
                    timePicker.SetControlsValue(newTime);
                }
            }
        }

        private static void OnUIChanged(DependencyObject sender, DependencyPropertyChangedEventArgs e)
        {
            if (!TimeFrequencyPicker._suspended)
            {
                TimeFrequencyPicker timePicker = (TimeFrequencyPicker)sender;
                using (timePicker.Suspend())
                {
                    TimeSpan? newTime = timePicker.GetValueFromControls();
                    timePicker.SelectedTime = newTime;
                }
            }
        }

        private int? ParseUIPart(string uiValue)
        {
            int parsedValue;
            return int.TryParse(uiValue, out parsedValue) ? parsedValue : (int?)null;
        }

        private string FormatUIPart(string value)
        {
            return !value.IsNullOrWhiteSpace() ? value.Trim().PadLeft(2, '0') : value;
        }

        private TimeSpan? GetValueFromControls()
        {
            TimeSpan? selectedTime;

            int? hours = null;
            int? minutes = ParseUIPart(SelectedMinutes);
            int? seconds = null;

            switch (DisplayMode)
            {
                case TimeFrequencyPickerDisplayMode.HoursMinutes:
                    hours = ParseUIPart(SelectedHours);
                    selectedTime = hours != null && minutes != null ? new TimeSpan(hours.Value, minutes.Value, 0) : (TimeSpan?)null;
                    break;
                case TimeFrequencyPickerDisplayMode.MinutesSeconds:
                    seconds = ParseUIPart(SelectedSeconds);
                    selectedTime = minutes != null && seconds != null ? new TimeSpan(0, minutes.Value, seconds.Value) : (TimeSpan?)null;
                    break;
                default:
                    hours = ParseUIPart(SelectedHours);
                    seconds = ParseUIPart(SelectedSeconds);
                    selectedTime = hours != null && minutes != null && seconds != null ? new TimeSpan(hours.Value, minutes.Value, seconds.Value) : (TimeSpan?)null;
                    break;
            }

            if (selectedTime == null || selectedTime > MaxTime || selectedTime < MinTime)
                return null;
            else
                return selectedTime;
        }

        private void SetControlsValue(TimeSpan? ts)
        {
            if (ts != null)
            {
                SelectedHours = FormatUIPart(ts.Value.Hours.ToString(CultureInfo.InvariantCulture));
                SelectedMinutes = FormatUIPart(ts.Value.Minutes.ToString(CultureInfo.InvariantCulture));
                SelectedSeconds = FormatUIPart(ts.Value.Seconds.ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                SelectedHours = null;
                SelectedMinutes = null;
                SelectedSeconds = null;
            }
        }

        private void HandlePreviewKeyDown(object sender, KeyEventArgs e)
        {
            TextBox txt = (TextBox)sender;
            previousCaretIndex = txt.CaretIndex;
        }

        private void HoursKeyUp(object sender, KeyEventArgs e)
        {
            if (_txtHours.Text.Length == previousCaretIndex)
            {
                if (e.Key == Key.Right)
                {
                    previousCaretIndex = -1;
                    _txtMinutes.Focus();
                    _txtMinutes.CaretIndex = 0;
                    _lastFocusedBox = _txtMinutes;
                }
                else
                {
                    int? digit = DigitFromKey(e.Key);
                    if (digit != null)
                    {
                        using (Suspend())
                        {
                            previousCaretIndex = -1;
                            _txtMinutes.Text = digit.Value.ToString(CultureInfo.InvariantCulture);
                            _txtMinutes.Focus();
                            _txtMinutes.CaretIndex = 1;
                            _lastFocusedBox = _txtMinutes;
                        }
                    }
                }
            }
        }

        private void HandleMinutesKeyUp(object sender, KeyEventArgs e)
        {
            if (previousCaretIndex == 0 && _txtMinutes.CaretIndex == 0)
            {
                if (e.Key == Key.Left)
                {
                    if (DisplayMode == TimeFrequencyPickerDisplayMode.HoursMinutes)
                    {
                        _txtHours.Focus();
                        _txtHours.CaretIndex = 2;
                        _lastFocusedBox = _txtHours;
                    }
                }
                else if (e.Key == Key.Right && DisplayMode == TimeFrequencyPickerDisplayMode.MinutesSeconds)
                {
                    _txtSeconds.Focus();
                    _txtSeconds.CaretIndex = 0;
                    _lastFocusedBox = _txtSeconds;
                }
                else if (e.Key == Key.Back)
                {
                    _txtHours.Focus();
                    _txtHours.CaretIndex = 2;
                    _lastFocusedBox = _txtSeconds;
                }
            }
            else if (_txtMinutes.Text.Length == previousCaretIndex)
            {
                if (e.Key == Key.Right)
                {
                    previousCaretIndex = -1;
                    _txtSeconds.Focus();
                    _txtSeconds.CaretIndex = 0;
                    _lastFocusedBox = _txtSeconds;
                }
                else
                {
                    int? digit = DigitFromKey(e.Key);
                    if (digit != null)
                    {
                        using (Suspend())
                        {
                            previousCaretIndex = -1;
                            _txtSeconds.Text = digit.Value.ToString(CultureInfo.InvariantCulture);
                            _txtSeconds.Focus();
                            _txtSeconds.CaretIndex = 1;
                            _lastFocusedBox = _txtSeconds;
                        }
                    }
                }
            }
        }

        private void HandleSecondsKeyUp(object sender, KeyEventArgs e)
        {
            if (previousCaretIndex == 0 && _txtSeconds.CaretIndex == 0)
            {
                if (e.Key == Key.Left || e.Key == Key.Back)
                {
                    _txtMinutes.Focus();
                    _txtMinutes.CaretIndex = 2;
                    _lastFocusedBox = _txtMinutes;
                }
            }
        }

        private int? DigitFromKey(Key key)
        {
            if (key >= Key.D0 && key <= Key.D9)
            {
                return key - Key.D0;
            }
            else if (key >= Key.NumPad0 && key <= Key.NumPad9)
            {
                return key - Key.NumPad0;
            }
            else
                return null;
        }

        private void HandleTextBoxGotFocus(object sender, RoutedEventArgs e)
        {
            _lastFocusedBox = (TextBox)sender;
            _lastFocusedBox.SelectAll();
        }

        private void HandleTextBoxLostFocus(object sender, RoutedEventArgs e)
        {
            TextBox box = (TextBox)sender;
            box.Text = FormatUIPart(box.Text);
        }

        private void HandleUserControlGotFocus(object sender, RoutedEventArgs e)
        {
            if ((_txtHours.Visibility == Visibility.Visible && !_txtHours.IsFocused) && !_txtMinutes.IsFocused)
            {
                switch (DisplayMode)
                {
                    case TimeFrequencyPickerDisplayMode.Default:
                        _txtSeconds.Focus();
                        _lastFocusedBox = _txtSeconds;
                        break;
                    case TimeFrequencyPickerDisplayMode.HoursMinutes:
                        _txtHours.Focus();
                        _lastFocusedBox = _txtHours;
                        break;
                    default:
                        break;
                }
            }

            if (_txtHours.Visibility == Visibility.Collapsed & !this._txtMinutes.IsFocused && !_txtSeconds.IsFocused)
            {
                _txtMinutes.Focus();
                _lastFocusedBox = _txtMinutes;
            }
        }

        private void HandleUserControlLostFocus(object sender, RoutedEventArgs e)
        {
            if (_lastFocusedBox == _txtHours)
            {
                if (_txtHours.Text.IsNullOrWhiteSpace() || _txtMinutes.IsNullOrWhiteSpace())
                {
                    _txtHours.Text = string.Empty;
                    _txtMinutes.Text = string.Empty;
                }
            }
            else if (_lastFocusedBox == _txtMinutes)
            {
                if (DisplayMode == TimeFrequencyPickerDisplayMode.HoursMinutes)
                {
                    if (_txtHours.Text.IsNullOrWhiteSpace() || _txtMinutes.IsNullOrWhiteSpace())
                    {
                        _txtHours.Text = string.Empty;
                        _txtMinutes.Text = string.Empty;
                    }
                }
                else
                {
                    if (_txtMinutes.Text.IsNullOrWhiteSpace() || _txtSeconds.IsNullOrWhiteSpace())
                    {
                        _txtMinutes.Text = string.Empty;
                        _txtSeconds.Text = string.Empty;
                    }
                }
            }
            else if (_lastFocusedBox == _txtSeconds)
            {
                if (_txtMinutes.Text.IsNullOrWhiteSpace() || _txtSeconds.IsNullOrWhiteSpace())
                {
                    _txtMinutes.Text = string.Empty;
                    _txtSeconds.Text = string.Empty;
                }
            }
        }

        private static bool _suspended = false;

        private class Suspender : IDisposable
        {
            public Suspender()
            {
                _suspended = true;
            }

            public void Dispose()
            {
                _suspended = false;
            }
        }

        private Suspender Suspend()
        {
            return new Suspender();
        }

        public UIElement ParentWindow
        {
            get { return (UIElement)GetValue(ParentWindowProperty); }
            set { SetValue(ParentWindowProperty, value); }
        }

        public static readonly DependencyProperty ParentWindowProperty =
            DependencyProperty.Register("ParentWindow", typeof(UIElement), typeof(TimeFrequencyPicker), new UIPropertyMetadata(null));
    }
}