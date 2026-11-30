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
using RETIAMM.Device.Boxes;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Controls;

namespace RETIAMM.Device.Views.Enigma.DroneKompact
{
    /// <summary>
    /// Interaction logic for AdvancedSettingsForDroneKompactView.xaml
    /// </summary>
    public partial class AdvancedSettingsForDroneKompactView : DeviceBaseUserControl
    {
        public AdvancedSettingsForDroneKompactView()
            : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                ucDeviceActivity.ClearContent();
                ucDeviceActivity.HideConfigurationBox();
                dpCommands.Children.Clear();

                if (AdvancedSettingsStatusBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new AdvancedSettingsStatusBoxWriteUserControl(device.Model));

                if (LogSettingsBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new LogSettingsBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
