using RETIAMM.Contracts.Devices;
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

namespace RETIAMM.Device.Controls.Batteries
{
    /// <summary>
    /// Interaction logic for BatteryChangeCTRWriteUserControl.xaml
    /// </summary>
    public partial class BatteryChangeCTRWriteUserControl : UserControl
    {
        public BatteryChangeCTRWriteUserControl(IDeviceModel model)
        {
            InitializeComponent();

            if (BatteryM1CTRWriteUserControl.Supports(model))
                spBatteryChangeCTR.Children.Add(new BatteryM1CTRWriteUserControl());
            if (BatteryM2CTRWriteUserControl.Supports(model))
                spBatteryChangeCTR.Children.Add(new BatteryM2CTRWriteUserControl());
            if (BatteryM3CTRWriteUserControl.Supports(model))
                spBatteryChangeCTR.Children.Add(new BatteryM3CTRWriteUserControl());
            if (BatteryM4CTRWriteUserControl.Supports(model))
                spBatteryChangeCTR.Children.Add(new BatteryM4CTRWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsBatteryChangeCTRSupported(model)
                && (BatteryM1CTRWriteUserControl.Supports(model)
                    || BatteryM2CTRWriteUserControl.Supports(model)
                    || BatteryM3CTRWriteUserControl.Supports(model)
                    || BatteryM4CTRWriteUserControl.Supports(model));
        }
    }
}
