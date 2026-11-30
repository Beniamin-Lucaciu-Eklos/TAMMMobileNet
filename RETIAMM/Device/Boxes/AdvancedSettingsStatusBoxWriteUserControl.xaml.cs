using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RETIAMM.Device.Controls.Sigilli;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for AdvancedSettingsStatusBoxWriteUserControl.xaml
    /// </summary>
    public partial class AdvancedSettingsStatusBoxWriteUserControl : UserControl
    {
        public AdvancedSettingsStatusBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public AdvancedSettingsStatusBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (DeviceStatusWriteUserControl.Supports(model))
            {
                if (SigilloHWEcorReadUserControl.Supports(model))
                {
                    var ucSigilloHWEcor = new SigilloHWEcorReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHWEcor.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyBottomMargin");

                    StackPanel spSigillo = new SigilloProgramStackPanel(ucSigilloHWEcor);
                    spContent.Children.Add(spSigillo);
                }

                spContent.Children.Add(new DeviceStatusWriteUserControl());
            }

            if (PM1OrfanoWriteUserControl.Supports(model))
                spContent.Children.Add(new PM1OrfanoWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return DeviceStatusWriteUserControl.Supports(model)
                || PM1OrfanoWriteUserControl.Supports(model);
        }
    }
}