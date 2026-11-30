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
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Controls.Valve;
using RETIAMM.Device.Boxes;
using RETIAMM.BL.Security;
using RETIAMM.MVVM.ModernUI.Controls;

namespace RETIAMM.Device.Views.Meter
{
    /// <summary>
    /// Interaction logic for ValveConfigurationView.xaml
    /// </summary>
    public partial class ValveConfigurationForMeterView : DeviceBaseUserControl
    {
        public ValveConfigurationForMeterView()
            : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                ucDeviceActivity.ClearContent();
                dpCommands.Children.Clear();

                bool showConfigurationAndProceedButton = false;

                if (ValveConfigurationBoxWriteUserControl.Supports(device.Model))
                {
                    ucDeviceActivity.AddContent(new ValveConfigurationBoxWriteUserControl(device.Model));
                    showConfigurationAndProceedButton = true;
                }

                if (LeakageTestParametersBoxWriteUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new LeakageTestParametersBoxWriteUserControl(device.Model));

                if (UIDeviceRules.IsOpenValveOutputStateWriteSupported(device.Model))
                {
                    var btnOpenValve = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonOpenValveStyle"));
                    dpCommands.Children.Add(btnOpenValve);
                }

                if (UIDeviceRules.IsCloseValveOutputStateWriteSupported(device.Model))
                {
                    var btnCloseValve = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonCloseValveStyle"));
                    dpCommands.Children.Add(btnCloseValve);
                }

                if (UIDeviceRules.IsOpenSupplyOutputStateWriteSupported(device.Model))
                {
                    var btnOpenSupply = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonOpenSupplyStyle"));
                    dpCommands.Children.Add(btnOpenSupply);
                }

                if (UIDeviceRules.IsCloseSupplyOutputStateWriteSupported(device.Model))
                {
                    var btnCloseSupply = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarButtonCloseSupplyStyle"));
                    dpCommands.Children.Add(btnCloseSupply);
                }

                if (!showConfigurationAndProceedButton)
                {
                    ucDeviceActivity.HideConfigurationBox();
                    cmbProceed.Visibility = Visibility.Hidden;
                }
                    
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}