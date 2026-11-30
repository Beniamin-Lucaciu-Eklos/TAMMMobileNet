using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Events;
using RETIAMM.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;

namespace RETIAMM.CustomUI
{
    public class DateTimeIntervalViewModel : RETIAMMViewModelBase
    {
        public DateTimeIntervalViewModel()
               : this(null, null, null, false)
        {
        }

        public DateTimeIntervalViewModel(RETIAMMViewModelBase parent, string propertyName, RETIAMMValueInfo<bool> isFlagEventLogEnabled, bool isEnabledDefaultHoursMinutes)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            IsEnabledDefaultHoursMinutes = isEnabledDefaultHoursMinutes;
            IsFlagEventLogEnabled = isFlagEventLogEnabled;

            Initialize();
            Bind();
            Validate();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            BeginDateTime = new DateWithHoursMinutesViewModel(this, FormatValidationPropertyWithParentPropertyName("BeginDateTime"), IsEnabledDefaultHoursMinutes);
            EndDateTime = new DateWithHoursMinutesViewModel(this, FormatValidationPropertyWithParentPropertyName("EndDateTime"), IsEnabledDefaultHoursMinutes);
            IsFlagEventLogEnabled.ValueChanged += new EventHandler<EventArgs>(IsFlagEventLogEnabled_ValueChanged).MakeWeak(eh => IsFlagEventLogEnabled.ValueChanged -= eh);
        }

        private void IsFlagEventLogEnabled_ValueChanged(object sender, EventArgs e)
        {
            using (MaskChanges())
            {
                BeginDateTime.FullDateTimeChange.ValidationContext.Validate(BeginDateTime.FullDateTimeChange.PropertyName, BeginDateTime.FullDateTimeChange);
                EndDateTime.FullDateTimeChange.ValidationContext.Validate(EndDateTime.FullDateTimeChange.PropertyName, EndDateTime.FullDateTimeChange);
            }
        }

        public void SetupValidations(RETIAMMViewModelBase context, bool isSupported)
        {
            BeginDateTime.SetupValidations(context, () => IsFlagEventLogEnabled.Value, isSupported);
            EndDateTime.SetupValidations(context, () => IsFlagEventLogEnabled.Value, isSupported, BeginDateTime);
        }

        public void Bind(DateTime? beginDateTime, DateTime? endDateTime)
        {
            BeginDateTime.SetFullDateTime(beginDateTime);
            EndDateTime.SetFullDateTime(endDateTime);
        }

        public bool IsEnabledDefaultHoursMinutes { get; protected set; }

        public RETIAMMValueInfo<bool> IsFlagEventLogEnabled { get; protected set; }

        public DateWithHoursMinutesViewModel BeginDateTime { get; protected set; }

        public DateWithHoursMinutesViewModel EndDateTime { get; protected set; }
    }
}
