using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device
{
    public abstract class DeviceBaseUserControl : UserControl
    {
        public DeviceBaseUserControl()
        {
            this.Loaded += new RoutedEventHandler(DeviceBaseUserControl_Loaded);
            this.Unloaded += DeviceBaseUserControl_Unloaded;
        }

        private void DeviceBaseUserControl_Loaded(object sender, RoutedEventArgs e)
        {
            IDeviceAttachService svcDevice = DataContext as IDeviceAttachService;

            if (svcDevice != null)
            {
                svcDevice.DeviceAttached += OnDeviceAttached;
                CreateControls(svcDevice.Device);
            }
        }

        private void DeviceBaseUserControl_Unloaded(object sender, RoutedEventArgs e)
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

        protected abstract void CreateControls(IDevice device);
    }
}