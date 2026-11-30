using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Firmware;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for FirmwareUpdateBoxForMeterReadUserControl.xaml
    /// </summary>
    public partial class FirmwareBoxForMeterReadUserControl : UserControl
    {
        public FirmwareBoxForMeterReadUserControl()
        {
            InitializeComponent();
        }

        public FirmwareBoxForMeterReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (MetrologicalFirmwareVersionUserControl.Supports(model))
                spContent.Children.Add(new MetrologicalFirmwareVersionUserControl());

            if (NonMetrologicalFirmwareVersionReadUserControl.Supports(model))
                spContent.Children.Add(new NonMetrologicalFirmwareVersionReadUserControl());

            if (FWReadUserControl.Supports(model))
                spContent.Children.Add(new FWReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return MetrologicalFirmwareVersionUserControl.Supports(model)
                || NonMetrologicalFirmwareVersionReadUserControl.Supports(model)
                || FWReadUserControl.Supports(model);
        }
    }
}