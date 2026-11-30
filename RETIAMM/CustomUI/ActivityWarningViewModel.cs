using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Threading;
using RETIAMM.MVVM.Commands;
using RETIAMM.Device.ViewModels;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.CustomUI
{
    public class ActivityWarningViewModel : RETIAMMViewModelBase
    {
        public ActivityWarningViewModel()
            : base(null, null, validateAfterUILoaded: false)
        {
            Initialize();
        }

        protected override void Initialize()
        {
            IsActive = new ObservableValue<bool>("IsActive");
            Description = new ObservableValue<string>("Description");
        }

        public ObservableValue<bool> IsActive { get; protected set; }

        public ObservableValue<string> Description { get; protected set; }
    }
}