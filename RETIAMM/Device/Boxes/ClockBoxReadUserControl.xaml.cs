using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Clock;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for DateAndTimeBoxUserControl.xaml
    /// </summary>
    public partial class ClockBoxReadUserControl : UserControl
    {
        public ClockBoxReadUserControl()
        {
            InitializeComponent();
        }

        public ClockBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (ClockReadUserControl.Supports(model))
                spContent.Children.Add(new ClockReadUserControl());

            if (DaylightSavingsEnabledReadUserControl.Supports(model))
                spContent.Children.Add(new DaylightSavingsEnabledReadUserControl());

            if (TimeZoneReadUserControl.Supports(model))
                spContent.Children.Add(new TimeZoneReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return ClockReadUserControl.Supports(model)
                    || DaylightSavingsEnabledReadUserControl.Supports(model)
                    || TimeZoneReadUserControl.Supports(model);
        }
    }
}