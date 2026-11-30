using RETIAMM.Device.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.WorkOrder;
using System.Windows;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device
{
    public abstract class DeviceActivityReadBaseViewModel : DeviceActivityBaseViewModel
    {

        public DeviceActivityReadBaseViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause, bool validateAfterUILoaded)
            : this(parent, new ViewState(), activityCause, validateAfterUILoaded)
        {
        }

        public DeviceActivityReadBaseViewModel(WorkOrderPerformViewModel parent, ViewState viewState, DeviceActivityCauses? activityCause, bool validateAfterUILoaded)
            : base(parent, activityCause, validateAfterUILoaded)
        {
            ViewState = viewState;
            Initialize();
            Bind();
            CreateCommands();
            EnsureMenuItems();
            AcceptChanges();
        }

        protected ViewState ViewState { get; private set; }

        public Visibility ProceedVisibility { get { return Visibility.Collapsed; } }
    }
}
