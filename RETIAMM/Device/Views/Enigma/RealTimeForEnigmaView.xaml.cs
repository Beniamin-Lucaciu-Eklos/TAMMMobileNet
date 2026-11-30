using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Boxes;

namespace RETIAMM.Device.Views.Enigma
{
    /// <summary>
    /// Interaction logic for RealTimeForEnigmaView.xaml
    /// </summary>
    public partial class RealTimeForEnigmaView : DeviceBaseUserControl
    {
        public RealTimeForEnigmaView()
            : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                ucDeviceActivity.HideConfigurationBox();
                ucDeviceActivity.ClearContent();
                dpCommands.Children.Clear();
                
                if (ReadingsBoxReadUserControl.Supports(device.Model))
                    ucDeviceActivity.AddContent(new ReadingsBoxReadUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
