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
using RETIAMM.Device.Controls.General;
using RETIAMM.Device.Controls.GeneralInformations;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.Communication.Sim;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for SimBoxWriteUserControl.xaml
    /// </summary>
    public partial class SimBoxWriteUserControl : UserControl
    {
        public SimBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public SimBoxWriteUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            if (SimOnChipWriteUserControl.Supports(model))
                spContent.Children.Add(new SimOnChipWriteUserControl());

            if (SimICCIDWriteUserControl.Supports(model))
                spContent.Children.Add(new SimICCIDWriteUserControl());

            if (SimTelephoneNumberWriteUserControl.Supports(model))
                spContent.Children.Add(new SimTelephoneNumberWriteUserControl());

            if (SimPinWriteUserControl.Supports(model))
                spContent.Children.Add(SimPinWriteUserControl.Create("SimPin"));

            if (PLMNWriteUserControl.Supports(model))
                spContent.Children.Add(new PLMNWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return SimOnChipWriteUserControl.Supports(model)
                || SimICCIDWriteUserControl.Supports(model)
                || SimTelephoneNumberWriteUserControl.Supports(model)
                || SimPinWriteUserControl.Supports(model)
                || PLMNWriteUserControl.Supports(model);
        }
    }
}
