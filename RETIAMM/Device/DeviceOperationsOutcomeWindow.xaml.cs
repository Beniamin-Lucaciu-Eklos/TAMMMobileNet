using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls.Communication;
using System;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.Device
{
    /// <summary>
    /// Interaction logic for DeviceOperationsOutcomeWindow.xaml
    /// </summary>
    public partial class DeviceOperationsOutcomeWindow
    {
        public DeviceOperationsOutcomeWindow()
        {
            InitializeComponent();

            this.Loaded += new RoutedEventHandler(DeviceOperationsOutcomeWindow_Loaded);
            this.Unloaded += DeviceOperationsOutcomeWindow_Unloaded;
        }

        private void DeviceOperationsOutcomeWindow_Loaded(object sender, RoutedEventArgs e)
        {
            IDeviceAttachService svcDevice = DataContext as IDeviceAttachService;

            if (svcDevice != null)
            {
                svcDevice.DeviceAttached += OnDeviceAttached;
                CreateControls(svcDevice.Device);
            }
        }

        private void DeviceOperationsOutcomeWindow_Unloaded(object sender, RoutedEventArgs e)
        {
            IDeviceAttachService svcDevice = DataContext as IDeviceAttachService;

            if (svcDevice != null)
            {
                svcDevice.DeviceAttached -= OnDeviceAttached;
            }
        }

        private void OnDeviceAttached(object sender, DeviceAttachEventArgs e)
        {
            CreateControls(e.Device);
        }

        protected void CreateControls(IDevice device)
        {
            try
            {              
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
