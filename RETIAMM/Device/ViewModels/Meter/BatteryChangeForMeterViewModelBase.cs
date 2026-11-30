using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;

namespace RETIAMM.Device.ViewModels.Meter
{
    public abstract class BatteryChangeForMeterViewModelBase : DeviceActivityWriteBaseViewModel
    {
        public BatteryChangeForMeterViewModelBase(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.BatteryChange, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            ProceedVisibility = Visibility.Collapsed;

            HeaderTitle = ResourcesHelper.FindResourceString("ReplaceBattery");
            HeaderIcon = ResourcesHelper.ImageHeaderBatteryChange;
        }

        public override void OnSetupActivityForWriting()
        {
        }

        protected override void OnDeviceContentChanged()
        {
            try
            {
                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}