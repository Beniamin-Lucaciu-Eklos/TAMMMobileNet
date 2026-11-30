using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Boxes.Enigma
{
    /// <summary>
    /// Interaction logic for DroneKompactModemConfigurationBoxWriteUserControl.xaml
    /// </summary>
    public partial class DroneKompactModemConfigurationBoxWriteUserControl : UserControl
    {
        public DroneKompactModemConfigurationBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public DroneKompactModemConfigurationBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (SimBoxWriteUserControl.Supports(model))
                spContent.Children.Add(new SimBoxWriteUserControl(model));

            if (GprsBoxWriteUserControl.Supports(model))
                spContent.Children.Add(new GprsBoxWriteUserControl(model));

            if (AddressesSettingsBoxWriteUserControl.Supports(model))
                spContent.Children.Add(new AddressesSettingsBoxWriteUserControl(model));
        }

        public static bool Supports(IDeviceModel model)
        {
            return SimBoxWriteUserControl.Supports(model)
                || GprsBoxWriteUserControl.Supports(model)
                || AddressesSettingsBoxWriteUserControl.Supports(model);
        }
    }
}