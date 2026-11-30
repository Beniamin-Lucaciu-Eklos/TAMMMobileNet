using RETIAMM.Common.Events;
using RETIAMM.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.CustomUI
{
    public class TimeIntervalPickersViewModel : RETIAMMViewModelBase
    {
        public TimeIntervalPickersViewModel()
               : this(null, null, null)
        {
        }

        public TimeIntervalPickersViewModel(RETIAMMViewModelBase parent, string propertyName, RETIAMMValueInfo<bool> isFlagEventLogEnabled)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            IsFlagEventLogEnabled = isFlagEventLogEnabled;

            Initialize();
            Bind();
            Validate();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            From = new RETIAMMValueInfo<TimeSpan?>(this, FormatValidationPropertyWithParentPropertyName("From"));
            To = new RETIAMMValueInfo<TimeSpan?>(this, FormatValidationPropertyWithParentPropertyName("To"));
            To.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            IsFlagEventLogEnabled.ValueChanged += new EventHandler<EventArgs>(IsFlagEventLogEnabled_ValueChanged).MakeWeak(eh => IsFlagEventLogEnabled.ValueChanged -= eh);
        }

        private void IsFlagEventLogEnabled_ValueChanged(object sender, EventArgs e)
        {
            using (MaskChanges())
            {
                From.ValidationContext.Validate(From.PropertyName, From);
                To.ValidationContext.Validate(To.PropertyName, To);
            }
        }

        public void SetupValidations(RETIAMMViewModelBase context, bool isSupported)
        {
            this.AddValidationForFromToTimes(context, From, To, IsFlagEventLogEnabled, isSupported);
        }

        public RETIAMMValueInfo<bool> IsFlagEventLogEnabled { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> From { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> To { get; protected set; }
    }
}
