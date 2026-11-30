using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.Device.DataReadings;
using RETIAMM.WorkOrder;
using RETIAMM.BL.Devices.Readings;
using System.IO;
using RETIAMM.BL.Export;
using System.Threading;
using RETIAMM.BL.Settings;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.BL.Devices;

namespace RETIAMM.Device.ViewModels
{
    public abstract class DataReadingsMainBaseViewModel : DeviceActivityWriteBaseViewModel
    {
        public DataReadingsMainBaseViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause, bool validateAfterUILoaded)
            : base(parent, activityCause, validateAfterUILoaded)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            HasResults = new RETIAMMValueInfo<bool>(this, "HasResults");
        }

        public RETIAMMValueInfo<bool> HasResults { get; private set; }

        protected abstract bool HasAtLeastOneResult();
    }
}