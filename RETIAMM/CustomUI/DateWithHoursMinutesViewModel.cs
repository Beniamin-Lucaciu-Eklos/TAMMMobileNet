using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.CustomUI
{
    public class DateWithHoursMinutesViewModel : RETIAMMViewModelBase
    {
        public DateWithHoursMinutesViewModel()
               : this(null, null, false)
        {
        }

        public DateWithHoursMinutesViewModel(RETIAMMViewModelBase parent, string propertyName, bool isEnabledDefaultHoursMinutes)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            IsEnabledDefaultHoursMinutes = isEnabledDefaultHoursMinutes;
            Initialize();
            Bind(null);
            Validate();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            FullDateTimeChange = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("FullDateTimeChange"));
            FullDateTimeChange.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            Date = new RETIAMMValueInfo<DateTime?>(this, FormatValidationPropertyWithParentPropertyName("Date"));
            Date.ValueChanged += (new EventHandler<EventArgs>(DateChange_ValueChanged)).MakeWeak(eh => Date.ValueChanged -= eh);
            HoursMinutes = new RETIAMMValueInfo<TimeSpan?>(this, FormatValidationPropertyWithParentPropertyName("HoursMinutes"));
            HoursMinutes.ValueChanged += (new EventHandler<EventArgs>(HoursMinutes_ValueChanged)).MakeWeak(eh => HoursMinutes.ValueChanged -= eh);
        }

        public void SetupValidations(RETIAMMViewModelBase context, Func<bool> isEnabled, bool isSupported)
        {
            this.AddValidationForDateWithTimePickerHoursMinutes(context, isEnabled, isSupported);
        }

        public void SetupValidations(RETIAMMViewModelBase context, Func<bool> isEnabled, bool isSupported, DateWithHoursMinutesViewModel vmBeginDateTimeHoursMinutes)
        {
            this.AddValidationForDateWithTimePickerHoursMinutes(context, isEnabled, isSupported);
            this.AddValidationForRangeBetweenTwoDateTimeHoursMinutes(context, isEnabled, isSupported, vmBeginDateTimeHoursMinutes);
        }

        private void DateChange_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                try
                {
                    FullDateTime = GetFullDateTime();

                    HoursMinutes.SetValue(FullDateTime != null ? (TimeSpan?)FullDateTime.Value.TimeOfDay : HoursMinutes.Value);
                    if (IsEnabledDefaultHoursMinutes && HoursMinutes.Value == null)
                        HoursMinutes.SetValue(TimeSpan.Zero);

                    FullDateTimeChange.ValidationContext.Validate(FullDateTimeChange.PropertyName, FullDateTimeChange);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }

        private void HoursMinutes_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                try
                {
                    FullDateTime = GetFullDateTime();
                    FullDateTimeChange.ValidationContext.Validate(FullDateTimeChange.PropertyName, FullDateTimeChange);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }

        private DateTime? GetFullDateTime()
        {
            return Date.Value != null && HoursMinutes.Value != null ?
                (DateTime?)new DateTime(Date.Value.Value.Year, Date.Value.Value.Month, Date.Value.Value.Day, HoursMinutes.Value.Value.Hours, HoursMinutes.Value.Value.Minutes, HoursMinutes.Value.Value.Seconds)
                 : null;
        }

        public void SetFullDateTime(DateTime? fullDateTime)
        {
            FullDateTime = fullDateTime;
            Bind(fullDateTime);
        }

        private void Bind(DateTime? fullDateTime)
        {
            if (fullDateTime != null)
            {
                Date.SetValue(fullDateTime.Value.Date);
                HoursMinutes.SetValue(fullDateTime.Value.TimeOfDay);
            }
            else
            {
                Date.SetValue(null);
                HoursMinutes.SetValue(null);
            }
        }

        public bool IsEnabledDefaultHoursMinutes { get; protected set; }

        public DateTime? FullDateTime { get; protected set; }

        public RETIAMMValueInfo<bool> FullDateTimeChange { get; protected set; }

        public RETIAMMValueInfo<DateTime?> Date { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> HoursMinutes { get; protected set; }
    }
}
