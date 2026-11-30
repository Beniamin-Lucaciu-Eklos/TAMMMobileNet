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
using RETIAMM.Device.Controls.Communication;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for CrossCallSettingsBoxWriteUserControl.xaml
    /// </summary>
    public partial class CrossCallSettingsBoxWriteUserControl : UserControl
    {
        public CrossCallSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public CrossCallSettingsBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (Client1WriteUserControl.Supports(model))
                spContent.Children.Add(new Client1WriteUserControl());

            if (Client2WriteUserControl.Supports(model))
                spContent.Children.Add(new Client2WriteUserControl());
        }
        
        public static bool Supports(IDeviceModel model)
        {
            return Client1WriteUserControl.Supports(model)
                || Client2WriteUserControl.Supports(model);
        }
    }
}
