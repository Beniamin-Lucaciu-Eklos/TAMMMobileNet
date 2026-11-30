using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Device.Boxes;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Controls;

namespace RETIAMM.Device.Views.Enigma.DroneKompact
{
    /// <summary>
    /// Interaction logic for DeviceMainForMeterView.xaml
    /// </summary>
    public partial class DeviceMainForDroneKompactView : DeviceBaseUserControl
    {
        public DeviceMainForDroneKompactView()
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

                if (FirmwareBoxForMeterReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new FirmwareBoxForMeterReadUserControl(device.Model));

                if (ClockBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new ClockBoxReadUserControl(device.Model));

                if (BillingBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new BillingBoxReadUserControl(device.Model));

                if (ReadingsBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new ReadingsBoxReadUserControl(device.Model));

                if (ValveBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new ValveBoxReadUserControl(device.Model));

                if (BatteriesBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new BatteriesBoxReadUserControl(device.Model));

                if (CommunicationBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new CommunicationBoxReadUserControl(device.Model));

                if (StatusBoxReadUserControl.Supports(device.Model))
                    spContent.Children.Add(new StatusBoxReadUserControl(device.Model));

                if (UIDeviceRules.IsEnigmaModemDiagnosticsRealTimeSupported(device.Model))
                {
                    var btnShowModemDiagnosticsRealTime = new UWPCommandBarButton(ResourcesHelper.FindResourceAs<Style>("DeviceCommandBarShowModemDiagnosticsRealTimeStyle"));
                    dpCommands.Children.Add(btnShowModemDiagnosticsRealTime);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}