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
using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.BL.Devices;
using RETIAMM.Device.Communication;
using RETIAMM.MVVM.ModernUI.Controls.Dialogs;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.Status;
using RETIAMM.Device.Controls.Diagnostics;
using RETIAMM.Device.Boxes;

namespace RETIAMM.Device.Views.Gateway
{
    /// <summary>
    /// Interaction logic for ResetCurrentDiagnosticsForGatewayView.xaml
    /// </summary>
    public partial class ResetCurrentDiagnosticsForGatewayView : DeviceBaseUserControl
    {
        public ResetCurrentDiagnosticsForGatewayView()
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

                if (DiagnosticsResetBoxWriteUserControl.Supports(device.Model))
                  ucDeviceActivity.AddContent(new DiagnosticsResetBoxWriteUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}