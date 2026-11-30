using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.Calibration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for MiniDLCalibrationBoxWriteUserControl.xaml
    /// </summary>
    public partial class MiniDLCalibrationBoxWriteUserControl : UserControl
    {
        public MiniDLCalibrationBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public MiniDLCalibrationBoxWriteUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            if (MiniDLCalibrationWriteUserControl.Supports(model))
                spContent.Children.Add(new MiniDLCalibrationWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return MiniDLCalibrationWriteUserControl.Supports(model);
        }
    }
}