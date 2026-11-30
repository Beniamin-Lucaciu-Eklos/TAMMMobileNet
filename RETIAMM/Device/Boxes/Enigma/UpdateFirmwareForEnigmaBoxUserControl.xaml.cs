using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Enigma.DroneKompact;
using RETIAMM.Device.Controls.Firmware;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.Boxes.Enigma
{
    /// <summary>
    /// Interaction logic for UpdateFirmwareForEnigmaBoxUserControl.xaml
    /// </summary>
    public partial class UpdateFirmwareForEnigmaBoxUserControl : UserControl
    {
        public UpdateFirmwareForEnigmaBoxUserControl()
        {
            InitializeComponent();
        }

        public UpdateFirmwareForEnigmaBoxUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (LastUploadFirmwareStatusForDroneKompactReadUserControl.Supports(model))
                spContent.Children.Add(new LastUploadFirmwareStatusForDroneKompactReadUserControl());

            if (FirmwareImageFileNameWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new Label
                {
                    Content = ResourcesHelper.FindResourceString("FirmwareImage"),
                    Style = ResourcesHelper.FindResourceAs<Style>("DeviceFieldLabelStyle")
                });

                spContent.Children.Add(new FirmwareImageFileNameWriteUserControl());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return LastUploadFirmwareStatusForDroneKompactReadUserControl.Supports(model)
                || FirmwareImageFileNameWriteUserControl.Supports(model);
        }
    }
}
