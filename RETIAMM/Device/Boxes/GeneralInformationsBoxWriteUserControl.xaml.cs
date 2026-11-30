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
using RETIAMM.Device.Controls.Clock;
using RETIAMM.Device.Controls.Billing;
using RETIAMM.Device.Controls.GeneralInformations;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.Common;
using RETIAMM.Device.Controls.Diagnostics;
using RETIAMM.Device.Controls.Enigma.DroneKompact;
using RETIAMM.Device.Controls.GPS;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for GeneralSettingsBoxUserControl.xaml
    /// </summary>
    public partial class GeneralInformationsBoxWriteUserControl : UserControl
    {
        public GeneralInformationsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public GeneralInformationsBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            try
            {
                spContent.Children.Clear();

                if (PlantCodeWriteUserControl.Supports(model))
                    spContent.Children.Add(new PlantCodeWriteUserControl());

                if (PDRWriteUserControl.Supports(model))
                    spContent.Children.Add(new PDRWriteUserControl());

                if (PODWriteUserControl.Supports(model))
                    spContent.Children.Add(new PODWriteUserControl());

                if (AuthorityCodeForDroneKompactWriteUserControl.Supports(model))
                    spContent.Children.Add(new AuthorityCodeForDroneKompactWriteUserControl());

                if (DiscoDLMSWriteControl.Supports(model))
                    spContent.Children.Add(new DiscoDLMSWriteControl());

                if (DiscoCTRWriteControl.Supports(model))
                    spContent.Children.Add(new DiscoCTRWriteControl());

                if (DiscoForDroneKompactWriteUserControl.Supports(model))
                    spContent.Children.Add(new DiscoForDroneKompactWriteUserControl());

                if (ClockWriteControl.Supports(model))
                    spContent.Children.Add(new ClockWriteControl());

                if (TimeZoneWriteUserControl.Supports(model))
                    spContent.Children.Add(new TimeZoneWriteUserControl());

                if (DaylightSavingsEnabledWriteControl.Supports(model))
                    spContent.Children.Add(new DaylightSavingsEnabledWriteControl());

                if (StartOfConventionalGasDayWriteUserControl.Supports(model))
                    spContent.Children.Add(new StartOfConventionalGasDayWriteUserControl());

                if (EnigmaDeviceWorkingModeWriteUserControl.Supports(model))
                    spContent.Children.Add(new EnigmaDeviceWorkingModeWriteUserControl());

                if (EnigmaPowerSupplyModeWriteUserControl.Supports(model))
                    spContent.Children.Add(new EnigmaPowerSupplyModeWriteUserControl());

                if (GeoPositionUserControl.Supports(model))
                    spContent.Children.Add(new GeoPositionUserControl());

                if (CustomerCodeWriteForDroneKompactUserControl.Supports(model))
                    spContent.Children.Add(new CustomerCodeWriteForDroneKompactUserControl());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return PlantCodeWriteUserControl.Supports(model)
                    || PDRWriteUserControl.Supports(model)
                    || PODWriteUserControl.Supports(model)
                    || AuthorityCodeForDroneKompactWriteUserControl.Supports(model)
                    || DiscoDLMSWriteControl.Supports(model)
                    || DiscoCTRWriteControl.Supports(model)
                    || DiscoForDroneKompactWriteUserControl.Supports(model)
                    || ClockWriteControl.Supports(model)
                    || TimeZoneWriteUserControl.Supports(model)
                    || DaylightSavingsEnabledWriteControl.Supports(model)
                    || StartOfConventionalGasDayWriteUserControl.Supports(model)
                    || EnigmaDeviceWorkingModeWriteUserControl.Supports(model)
                    || EnigmaPowerSupplyModeWriteUserControl.Supports(model)
                    || GeoPositionUserControl.Supports(model)
                    || CustomerCodeWriteForDroneKompactUserControl.Supports(model);
        }
    }
}