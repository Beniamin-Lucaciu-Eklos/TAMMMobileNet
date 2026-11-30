using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Billing;
using RETIAMM.Helpers;
using RETIAMM.Device.Controls.Enigma.DroneKompact;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for BillingBoxReadUserControl.xaml
    /// </summary>
    public partial class BillingBoxReadUserControl : UserControl
    {
        public BillingBoxReadUserControl()
        {
            InitializeComponent();
        }

        public BillingBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (VMReadUserControl.Supports(model))
                spContent.Children.Add(new VMReadUserControl());

            if (VBReadUserControl.Supports(model))
                spContent.Children.Add(new VBReadUserControl());

            if (VMEReadUserControl.Supports(model))
                spContent.Children.Add(new VMEReadUserControl());

            if (VEReadUserControl.Supports(model))
                spContent.Children.Add(new VEReadUserControl());

            if (StartOfConventionalGasDayReadUserControl.Supports(model))
                spContent.Children.Add(new StartOfConventionalGasDayReadUserControl());

            if (EndOfMetrologicalDayForDroneKompactReadUserControl.Supports(model))
                spContent.Children.Add(new EndOfMetrologicalDayForDroneKompactReadUserControl());

            if (ActiveEnergyImportReadUserControl.Supports(model))
                spContent.Children.Add(new ActiveEnergyImportReadUserControl());

            if (ActiveEnergyExportReadUserControl.Supports(model))
                spContent.Children.Add(new ActiveEnergyExportReadUserControl());

            if (ReactiveEnergyQIReadUserControl.Supports(model))
                spContent.Children.Add(new ReactiveEnergyQIReadUserControl());

            if (ReactiveEnergyQIIReadUserControl.Supports(model))
                spContent.Children.Add(new ReactiveEnergyQIIReadUserControl());

            if (ReactiveEnergyQIIIReadUserControl.Supports(model))
                spContent.Children.Add(new ReactiveEnergyQIIIReadUserControl());

            if (ReactiveEnergyQIVReadUserControl.Supports(model))
                spContent.Children.Add(new ReactiveEnergyQIVReadUserControl());

            if (MaxDemandActivePowerImportReadUserControl.Supports(model))
                spContent.Children.Add(new MaxDemandActivePowerImportReadUserControl());

            if (MaxDemandActivePowerExportReadUserControl.Supports(model))
                spContent.Children.Add(new MaxDemandActivePowerExportReadUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return VMReadUserControl.Supports(model)
                || VBReadUserControl.Supports(model)
                || VMEReadUserControl.Supports(model)
                || VEReadUserControl.Supports(model)
                || StartOfConventionalGasDayReadUserControl.Supports(model)
                || EndOfMetrologicalDayForDroneKompactReadUserControl.Supports(model)
                || ActiveEnergyImportReadUserControl.Supports(model)
                || ActiveEnergyExportReadUserControl.Supports(model)
                || ReactiveEnergyQIReadUserControl.Supports(model)
                || ReactiveEnergyQIIReadUserControl.Supports(model)
                || ReactiveEnergyQIIIReadUserControl.Supports(model)
                || ReactiveEnergyQIVReadUserControl.Supports(model)
                || MaxDemandActivePowerImportReadUserControl.Supports(model)
                || MaxDemandActivePowerExportReadUserControl.Supports(model);
        }
    }
}
