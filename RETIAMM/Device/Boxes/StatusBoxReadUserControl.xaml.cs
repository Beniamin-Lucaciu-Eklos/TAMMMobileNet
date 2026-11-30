using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Diagnostics;
using RETIAMM.Device.Controls.Readings;
using RETIAMM.Device.Controls.Status;
using RETIAMM.Device.Controls.Enigma.DroneKompact;
using RETIAMM.Device.Controls.GeneralInformations;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for StatusBoxReadUserControl.xaml
    /// </summary>
    public partial class StatusBoxReadUserControl : UserControl
    {
        public StatusBoxReadUserControl()
        {
            InitializeComponent();
        }

        public StatusBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (DeviceStatusReadUserControl.Supports(model))
                spContent.Children.Add(new DeviceStatusReadUserControl());

            if (MetrologicalLogBookEntriesInUseReadUserControl.Supports(model))
                spContent.Children.Add(new MetrologicalLogBookEntriesInUseReadUserControl());

            if (EventLogBookEntriesInUseReadUserControl.Supports(model))
                spContent.Children.Add(new EventLogBookEntriesInUseReadUserControl());

            if (NotEnrolledDetectedListEntriesInUseReadUserControl.Supports(model))
                spContent.Children.Add(new NotEnrolledDetectedListEntriesInUseReadUserControl());

            if (EnrolledDetectedListEntriesInUseReadUserControl.Supports(model))
                spContent.Children.Add(new EnrolledDetectedListEntriesInUseReadUserControl());

            if (WhiteListEntriesInfoReadUserControl.Supports(model))
                spContent.Children.Add(new WhiteListEntriesInfoReadUserControl());

            if (BlackListEntriesInUseReadUserControl.Supports(model))
                spContent.Children.Add(new BlackListEntriesInUseReadUserControl());

            if (CurrentDiagnosticUnitsMeterReadUserControl.Supports(model))
                spContent.Children.Add(new CurrentDiagnosticUnitsMeterReadUserControl());

            if (CurrentDiagnosticUnitsGatewayReadUserControl.Supports(model))
                spContent.Children.Add(new CurrentDiagnosticUnitsGatewayReadUserControl());

            if (CurrentDiagnosticCTRReadUserControl.Supports(model))
                spContent.Children.Add(new CurrentDiagnosticCTRReadUserControl());

            if (CurrentDiagnosticDataloggerReadUserControl.Supports(model))
                spContent.Children.Add(new CurrentDiagnosticDataloggerReadUserControl());

            if (CurrentDiagnosticsForDroneKompactReadUserControl.Supports(model))
                spContent.Children.Add(new CurrentDiagnosticsForDroneKompactReadUserControl());

            if (IMSetupReadUserControl.Supports(model))
                spContent.Children.Add(new IMSetupReadUserControl());

            if (CurrentDiagnosticModemItronGallusCellReadUserControl.Supports(model))
                spContent.Children.Add(new CurrentDiagnosticModemItronGallusCellReadUserControl());

            if (EnigmaDeviceWorkingModeReadUserControl.Supports(model))
                spContent.Children.Add(new EnigmaDeviceWorkingModeReadUserControl());

            if (EnigmaPowerSupplyModeReadUserControl.Supports(model))
                spContent.Children.Add(new EnigmaPowerSupplyModeReadUserControl());

            if (ChannelsConfigurationForDroneKompactReadUserControl.Supports(model))
                spContent.Children.Add(new ChannelsConfigurationForDroneKompactReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return DeviceStatusReadUserControl.Supports(model)
                || NotEnrolledDetectedListEntriesInUseReadUserControl.Supports(model)
                || EnrolledDetectedListEntriesInUseReadUserControl.Supports(model)
                || WhiteListEntriesInfoReadUserControl.Supports(model)
                || BlackListEntriesInUseReadUserControl.Supports(model)
                || MetrologicalLogBookEntriesInUseReadUserControl.Supports(model)
                || EventLogBookEntriesInUseReadUserControl.Supports(model)
                || CurrentDiagnosticUnitsMeterReadUserControl.Supports(model)
                || CurrentDiagnosticUnitsGatewayReadUserControl.Supports(model)
                || CurrentDiagnosticCTRReadUserControl.Supports(model)
                || CurrentDiagnosticDataloggerReadUserControl.Supports(model)
                || CurrentDiagnosticsForDroneKompactReadUserControl.Supports(model)
                || IMSetupReadUserControl.Supports(model)
                || CurrentDiagnosticModemItronGallusCellReadUserControl.Supports(model)
                || EnigmaDeviceWorkingModeReadUserControl.Supports(model)
                || EnigmaPowerSupplyModeReadUserControl.Supports(model)
                || ChannelsConfigurationForDroneKompactReadUserControl.Supports(model);
        }
    }
}
