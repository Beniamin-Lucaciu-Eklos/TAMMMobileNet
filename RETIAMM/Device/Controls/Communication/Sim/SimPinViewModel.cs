using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Extensions;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System.Linq.Expressions;
using RETIAMM.Common.IValue;

namespace RETIAMM.Device.Controls.Communication.Sim
{
    public class SimPinViewModel : RETIAMMViewModelBase
    {
        public SimPinViewModel()
            : this(null, null, null, null, false)
        {
        }

        public SimPinViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder, string pin, bool useAsMandatory)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize(workOrder, pin, useAsMandatory);
        }

        protected override void Initialize()
        {
            //nothing to do here
        }

        protected void Initialize(BLWorkOrder workOrder, string pin, bool useAsMandatory)
        {
            _useAsMandatory = useAsMandatory;
            WorkOrder = workOrder;
            SimPinValue = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName(PinValueArgs.PropertyName));
            OrganizerRows organizerRows = new OrganizerRows();
            SimPinValue.SetValue(pin);

            Initialize();
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            this.AddValidationForSimPin(context);
        }

        public BLWorkOrder WorkOrder { get; set; }

        private static readonly ValueInfoPropertyChangedEventArgs PinValueArgs = ValueInfoPropertyChangedEventArgs.Create<SimPinViewModel>(x => x.SimPinValue);
        public RETIAMMValueInfo<string> SimPinValue { get; protected set; }

        private bool _useAsMandatory;
        public bool UseAsMandatory
        {
            get { return _useAsMandatory; }
            set
            {
                _useAsMandatory = value;
                OnPropertyChanged(() => UseAsMandatory);
            }
        }

        public void NotifyChanges()
        {
            OnPropertyChanged(() => SimPinValue);
            OnPropertyChanged(() => UseAsMandatory);
        }
    }
}