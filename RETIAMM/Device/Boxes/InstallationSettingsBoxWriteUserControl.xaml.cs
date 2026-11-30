using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.General;
using RETIAMM.Device.Controls.Enigma.DroneKompact;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for InstallationSettingsBoxWriteUserControl.xaml
    /// </summary>
    public partial class InstallationSettingsBoxWriteUserControl : UserControl
    {
        public InstallationSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public InstallationSettingsBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (PM1InstallationModeWriteControl.Supports(model))
                spContent.Children.Add(new PM1InstallationModeWriteControl());

            if (LastPostCardReasonWriteUserControl.Supports(model))
                spContent.Children.Add(new LastPostCardReasonWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return PM1InstallationModeWriteControl.Supports(model)
                || LastPostCardReasonWriteUserControl.Supports(model);
        }
    }
}