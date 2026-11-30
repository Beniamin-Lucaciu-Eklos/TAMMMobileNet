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
    /// Interaction logic for UpdateFirmwareInformationsBoxUserControl.xaml
    /// </summary>
    public partial class UpdateFirmwareBoxWriteUserControl : UserControl
    {
        public UpdateFirmwareBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public UpdateFirmwareBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (FirmwareImageFileNameWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new Label
                {
                    Content = ResourcesHelper.FindResourceString("FirmwareImage"),
                    Style = ResourcesHelper.FindResourceAs<Style>("DeviceFieldLabelStyle")
                });

                spContent.Children.Add(new FirmwareImageFileNameWriteUserControl());

                if (FirmwareVersionReadUserControl.Supports(model))
                    spContent.Children.Add(new FirmwareVersionReadUserControl());
            }

            if (FirmwareHImageFileNameWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new Label
                {
                    Content = ResourcesHelper.FindResourceString("FirmwareImageH"),
                    Style = ResourcesHelper.FindResourceAs<Style>("DeviceFieldLabelStyle")
                });
                spContent.Children.Add(new FirmwareHImageFileNameWriteUserControl());

                if (FirmwareVersionHReadUserControl.Supports(model))
                    spContent.Children.Add(new FirmwareVersionHReadUserControl());
            }

            if (FirmwareLImageFileNameWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new Label
                {
                    Content = ResourcesHelper.FindResourceString("FirmwareImageL"),
                    Style = ResourcesHelper.FindResourceAs<Style>("DeviceFieldLabelStyle")
                });
                spContent.Children.Add(new FirmwareLImageFileNameWriteUserControl());

                if (FirmwareVersionLReadUserControl.Supports(model))
                    spContent.Children.Add(new FirmwareVersionLReadUserControl());
            }

            if (FirmwareVersionWriteUserControl.Supports(model))
                spContent.Children.Add(new FirmwareVersionWriteUserControl());

            if (FirmwareUpdateDLMSUniTSModeWriteUserControl.Supports(model))
                spContent.Children.Add(new FirmwareUpdateDLMSUniTSModeWriteUserControl());

            if (FirmwareUpdateKDLWriteUserControl.Supports(model))
                spContent.Children.Add(new FirmwareUpdateKDLWriteUserControl());

            if (FirmwareUpdateHashTagWriteUserControl.Supports(model))
                spContent.Children.Add(new FirmwareUpdateHashTagWriteUserControl());

            if (FirmwareUpdateKeyCWriteUserControl.Supports(model))
                spContent.Children.Add(new FirmwareUpdateKeyCWriteUserControl());

            if (FirmwareUpdatePreProtectedMessageWriteUserControl.Supports(model))
                spContent.Children.Add(new FirmwareUpdatePreProtectedMessageWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return FirmwareImageFileNameWriteUserControl.Supports(model)
                    || FirmwareLImageFileNameWriteUserControl.Supports(model)
                    || FirmwareHImageFileNameWriteUserControl.Supports(model)
                    || FirmwareVersionWriteUserControl.Supports(model)
                    || FirmwareUpdateDLMSUniTSModeWriteUserControl.Supports(model)
                    || FirmwareUpdateKDLWriteUserControl.Supports(model)
                    || FirmwareUpdateHashTagWriteUserControl.Supports(model)
                    || FirmwareUpdateKeyCWriteUserControl.Supports(model)
                    || FirmwareUpdatePreProtectedMessageWriteUserControl.Supports(model);
        }
    }
}
