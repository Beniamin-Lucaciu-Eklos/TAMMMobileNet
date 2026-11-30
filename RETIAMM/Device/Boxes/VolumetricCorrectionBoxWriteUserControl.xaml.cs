using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.GeneralInformations;
using RETIAMM.Device.Controls.VolumetricCorrection;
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

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for VolumetricCorrectionBoxWriteUserControl.xaml
    /// </summary>
    public partial class VolumetricCorrectionBoxWriteUserControl : UserControl
    {
        public VolumetricCorrectionBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public VolumetricCorrectionBoxWriteUserControl(IDeviceModel model)
          : this()
        {
            spContent.Children.Clear();

            if (AssociatedMeterSerialNumberWriteUserControl.Supports(model))
                spContent.Children.Add(new AssociatedMeterSerialNumberWriteUserControl());

            if (PulseWeightVMWriteUserControl.Supports(model))
                spContent.Children.Add(new PulseWeightVMWriteUserControl());

            if (AssociatedMeterSizeWriteUserControl.Supports(model))
                spContent.Children.Add(new AssociatedMeterSizeWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return AssociatedMeterSerialNumberWriteUserControl.Supports(model)
                || PulseWeightVMWriteUserControl.Supports(model)
                || AssociatedMeterSizeWriteUserControl.Supports(model);
        }
    }
}
