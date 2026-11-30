using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Events;
using RETIAMM.Common.Observable;
using RETIAMM.Common.IValue;
using RETIAMM.Extensions;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using System.Windows;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForMeterItaliaEcor4ViewModel : BatteryChangeForMeterViewModelBase
    {
        public BatteryChangeForMeterItaliaEcor4ViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            ProceedVisibility = Visibility.Visible;
        }

        protected override void SetupValidations()
        {
           
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
            values.BatteryChangeSettings.Value.Add(Batteries.M1, new BatteryInfo(true, Contracts.Devices.BatteryTypes.Single));
        }

    }
}