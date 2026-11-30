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

namespace RETIAMM.Device.Controls.Readings
{
    /// <summary>
    /// Interaction logic for FirmwareEventsFromToDownloadWriteUserControl.xaml
    /// </summary>
    public partial class FirmwareEventsFromToDownloadWriteUserControl : UserControl
    {
        public FirmwareEventsFromToDownloadWriteUserControl()
        {
            InitializeComponent();
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsDownloadFirmwareEventWithDateRangeSupported(model);
        }
    }
}
