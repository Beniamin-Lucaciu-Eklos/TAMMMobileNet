using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.CustomUI
{
    public class NotificationViewModel : RETIAMMViewModelBase
    {
        public NotificationViewModel(RETIAMMViewModelBase parent, BLWorkOrder workOrder, string destination, bool enableNotification)
            : base(parent, null, validateAfterUILoaded: false)
        {
            Initialize(workOrder, destination, enableNotification);
            SetupValidations();
        }

        protected override void Initialize()
        {
        }

        protected void Initialize(BLWorkOrder workOrder, string destination, bool enableNotification)
        {
            this.WorkOrder = workOrder;
            this.NotificationDestination = new RETIAMMValueInfo<string>(this, "NotificationDestination");
            this.NotificationDestination.SetValue(destination);

            this.EnableNotification = new RETIAMMValueInfo<bool>(this, "EnableNotification");
            this.EnableNotification.SetValue(enableNotification);

            this.Initialize();
        }

        private void SetupValidations()
        {

        }

        public BLWorkOrder WorkOrder { get; set; }

        public RETIAMMValueInfo<string> NotificationDestination { get; protected set; }

        public RETIAMMValueInfo<bool> EnableNotification { get; protected set; }

        public void NotifyChanges()
        {
            OnPropertyChanged(() => NotificationDestination);
            OnPropertyChanged(() => EnableNotification);
        }
    }
}
