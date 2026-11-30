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
using RETIAMM.Device.Controls.Firmware;
using RETIAMM.Device.Controls.General;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for UpdateFirmwareInformationsReadBoxUserControl.xaml
    /// </summary>
    public partial class FirmwareBoxReadUserControl : UserControl
    {
        public FirmwareBoxReadUserControl()
        {
            InitializeComponent();
        }

        public FirmwareBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (FWReadUserControl.Supports(model))
                spContent.Children.Add(new FWReadUserControl());

            if (MetrologicalFirmwareVersionUserControl.Supports(model))
                spContent.Children.Add(new MetrologicalFirmwareVersionUserControl());

            if (NonMetrologicalFirmwareVersionReadUserControl.Supports(model))
                spContent.Children.Add(new NonMetrologicalFirmwareVersionReadUserControl());

            if (FirmwareVersionHReadUserControl.Supports(model))
                spContent.Children.Add(new FirmwareVersionHReadUserControl());

            if (FirmwareVersionLReadUserControl.Supports(model))
                spContent.Children.Add(new FirmwareVersionLReadUserControl());        
        }

        public static bool Supports(IDeviceModel model)
        {
            return FWReadUserControl.Supports(model)
                    || NonMetrologicalFirmwareVersionReadUserControl.Supports(model)
                    || MetrologicalFirmwareVersionUserControl.Supports(model) 
                    || FirmwareVersionHReadUserControl.Supports(model)
                    || FirmwareVersionLReadUserControl.Supports(model);
        }
    }
}
