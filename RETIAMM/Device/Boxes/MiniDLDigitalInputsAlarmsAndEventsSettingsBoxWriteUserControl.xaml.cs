using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Alarms;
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
    /// Interaction logic for MiniDLDigitalInputsAlarmsAndEventsSettingsBoxWriteUserControl.xaml
    /// </summary>
    public partial class MiniDLDigitalInputsAlarmsAndEventsSettingsBoxWriteUserControl : UserControl
    {
        public MiniDLDigitalInputsAlarmsAndEventsSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public MiniDLDigitalInputsAlarmsAndEventsSettingsBoxWriteUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            if (MiniDLDigitalInputsAlarmsAndEventsWriteUserControl.Supports(model))
                spContent.Children.Add(new MiniDLDigitalInputsAlarmsAndEventsWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return MiniDLDigitalInputsAlarmsAndEventsWriteUserControl.Supports(model);
        }
    }
}
