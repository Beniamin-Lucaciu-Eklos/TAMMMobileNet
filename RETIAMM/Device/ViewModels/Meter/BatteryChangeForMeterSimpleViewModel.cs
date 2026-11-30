using RETIAMM.Contracts.WorkOrder;
using RETIAMM.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForMeterSimpleViewModel : BatteryChangeForMeterViewModelBase
    {
        public BatteryChangeForMeterSimpleViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }
    }
}
