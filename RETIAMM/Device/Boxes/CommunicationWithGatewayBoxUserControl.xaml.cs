using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Communication;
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
    /// Interaction logic for CommunicationWithGatewayBoxUserControl.xaml
    /// </summary>
    public partial class CommunicationWithGatewayBoxUserControl : UserControl
    {
        public CommunicationWithGatewayBoxUserControl()
        {
            InitializeComponent();
        }

        public CommunicationWithGatewayBoxUserControl(IDeviceModel model) 
            : this()
        {
            spContent.Children.Clear();

            if (EnableRadioModuleWriteControl.Supports(model))
                spContent.Children.Add(new EnableRadioModuleWriteControl());

            if (EnableModemWriteControl.Supports(model))
                spContent.Children.Add(new EnableModemWriteControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return EnableRadioModuleWriteControl.Supports(model)
                || EnableModemWriteControl.Supports(model);
        }
    }
}
