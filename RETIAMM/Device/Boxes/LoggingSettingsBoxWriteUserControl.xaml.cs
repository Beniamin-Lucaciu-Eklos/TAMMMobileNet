using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Readings;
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

namespace RETIAMM.Device.Controls.Boxes
{
    /// <summary>
    /// Interaction logic for LoggingSettingsBoxWriteUserControl.xaml
    /// </summary>
    public partial class LoggingSettingsBoxWriteUserControl : UserControl
    {
        public LoggingSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public LoggingSettingsBoxWriteUserControl(IDeviceModel model)
           : this()
        {
            spContent.Children.Clear();

            if (JanzTraceLoadProfilePeriodWriteUserControl.Supports(model))
                spContent.Children.Add(new JanzTraceLoadProfilePeriodWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return JanzTraceLoadProfilePeriodWriteUserControl.Supports(model);
        }
    }
}
