using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Boxes;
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

namespace RETIAMM.Device.Views.Datalogger
{
    /// <summary>
    /// Interaction logic for CloneConfigurationForDataloggerView.xaml
    /// </summary>
    public partial class CloneConfigurationForDataloggerView : DeviceBaseUserControl
    {
        public CloneConfigurationForDataloggerView() : base()
        {
            InitializeComponent();
        }
        protected override void CreateControls(IDevice device)
        {
            ucDeviceActivity.ClearContent();
            dpCommands.Children.Clear();

            try
            {
                if (CloneConfigurationBoxUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new CloneConfigurationBoxUserControl(device.Model));

                ucDeviceActivity.AddContent(new CloneConfigurationParamsBoxWriteUserControl());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
