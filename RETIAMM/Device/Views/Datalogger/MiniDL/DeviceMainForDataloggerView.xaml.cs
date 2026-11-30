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
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls.Firmware;
using RETIAMM.Device.Boxes;

namespace RETIAMM.Device.Views.Datalogger
{
    /// <summary>
    /// Interaction logic for DeviceMainForMeterView.xaml
    /// </summary>
    public partial class DeviceMainForDataloggerView : DeviceBaseUserControl
    {
        public DeviceMainForDataloggerView()
            : base()
        {
            InitializeComponent();
        }

        protected override void CreateControls(IDevice device)
        {
            try
            {
                spContent.Children.Clear();
                dpCommands.Children.Clear();

                if (GeneralInformationsBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new GeneralInformationsBoxReadUserControl(device.Model));

                if (FirmwareBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new FirmwareBoxReadUserControl(device.Model));

                if (ClockBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new ClockBoxReadUserControl(device.Model));

                if (TotalizersBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new TotalizersBoxReadUserControl(device.Model));

                if (BatteriesBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new BatteriesBoxReadUserControl(device.Model));

                if (CurrentPressureBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new CurrentPressureBoxReadUserControl(device.Model));

                if (CommunicationBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new CommunicationBoxReadUserControl(device.Model));

                if (StatusBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new StatusBoxReadUserControl(device.Model));
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}