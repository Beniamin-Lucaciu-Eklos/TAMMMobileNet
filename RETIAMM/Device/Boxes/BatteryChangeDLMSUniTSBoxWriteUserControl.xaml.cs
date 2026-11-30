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
using RETIAMM.Device.Controls;
using System.Windows.Controls.Primitives;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for BatteryChangeDLMSUniTSBoxWriteUserControl.xaml
    /// </summary>
    public partial class BatteryChangeDLMSUniTSBoxWriteUserControl : UserControl
    {
        public BatteryChangeDLMSUniTSBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public BatteryChangeDLMSUniTSBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (BatteryChangeDLMSUniTSWriteUserControl.Supports(model))
                spContent.Children.Add(new BatteryChangeDLMSUniTSWriteUserControl());

            if (BatteryChangeSamgasDLMSUniTSWriteUserControl.Supports(model))
                spContent.Children.Add(new BatteryChangeSamgasDLMSUniTSWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return BatteryChangeDLMSUniTSWriteUserControl.Supports(model)
                    || BatteryChangeSamgasDLMSUniTSWriteUserControl.Supports(model);
        }
    }
}