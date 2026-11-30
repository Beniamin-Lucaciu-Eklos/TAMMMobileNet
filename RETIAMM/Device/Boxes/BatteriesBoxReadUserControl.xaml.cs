using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Controls.Batteries;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for BatteriesBoxReadUserControl.xaml
    /// </summary>
    public partial class BatteriesBoxReadUserControl : UserControl
    {
        public BatteriesBoxReadUserControl()
        {
            InitializeComponent();
        }

        public BatteriesBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (Battery0RemainingUseTimeReadUserControl.Supports(model))
                spContent.Children.Add(new Battery0RemainingUseTimeReadUserControl());

            if (Battery1RemainingUseTimeReadUserControl.Supports(model))
                spContent.Children.Add(new Battery1RemainingUseTimeReadUserControl());

            if (Battery0RemainingUsePercentageReadUserControl.Supports(model))
                spContent.Children.Add(new Battery0RemainingUsePercentageReadUserControl());

            if (Battery1RemainingUsePercentageReadUserControl.Supports(model))
                spContent.Children.Add(new Battery1RemainingUsePercentageReadUserControl());

            if (BatteryEVCDRemainUseTimeReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryEVCDRemainUseTimeReadUserControl());

            if (BatteryModemRemainUseTimeReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryModemRemainUseTimeReadUserControl());

            if (BatteryM1CTRReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryM1CTRReadUserControl());

            if (BatteryM2CTRReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryM2CTRReadUserControl());

            if (BatteryM3CTRReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryM3CTRReadUserControl());

            if (BatteryM4CTRReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryM4CTRReadUserControl());

            if (BatteryStatusForDroneKompactReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryStatusForDroneKompactReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return Battery0RemainingUseTimeReadUserControl.Supports(model)
                    || Battery1RemainingUseTimeReadUserControl.Supports(model)
                    || Battery0RemainingUsePercentageReadUserControl.Supports(model)
                    || Battery1RemainingUsePercentageReadUserControl.Supports(model)
                    || BatteryEVCDRemainUseTimeReadUserControl.Supports(model)
                    || BatteryModemRemainUseTimeReadUserControl.Supports(model)
                    || BatteryM1CTRReadUserControl.Supports(model)
                    || BatteryM2CTRReadUserControl.Supports(model)
                    || BatteryM3CTRReadUserControl.Supports(model)
                    || BatteryM4CTRReadUserControl.Supports(model)
                    || BatteryStatusForDroneKompactReadUserControl.Supports(model);
        }
    }
}