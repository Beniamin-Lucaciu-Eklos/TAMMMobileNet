using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.Helpers;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Controls.AddressesSettings;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for AddressesSettingsBoxWriteUserControl.xaml
    /// </summary>
    public partial class AddressesSettingsBoxWriteUserControl : UserControl
    {
        public AddressesSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public AddressesSettingsBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (UIDeviceRules.IsMiniDLSupported(model))
                spContent.Children.Add(LabelWithComboxUserControl.Create("SelectedRetryStrategy", "ListRetryStrategy", ResourcesHelper.FindResourceString("RetriesStrategy")));

            if (MiniDLAddressesSettingWriteUserControl.Supports(model))
            {
                MiniDLAddressesSettingWriteUserControl addressesSettingUserControl1 = MiniDLAddressesSettingWriteUserControl.Create("AddressesSetting1");
                spContent.Children.Add(addressesSettingUserControl1);

                MiniDLAddressesSettingWriteUserControl addressesSettingUserControl2 = MiniDLAddressesSettingWriteUserControl.Create("AddressesSetting2");
                spContent.Children.Add(addressesSettingUserControl2);

                MiniDLAddressesSettingWriteUserControl addressesSettingUserControl3 = MiniDLAddressesSettingWriteUserControl.Create("AddressesSetting3");
                spContent.Children.Add(addressesSettingUserControl3);

                MiniDLAddressesSettingWriteUserControl addressesSettingUserControl4 = MiniDLAddressesSettingWriteUserControl.Create("AddressesSetting4");
                spContent.Children.Add(addressesSettingUserControl4);
            }

            if (MiniDLPeriodicStrategyWriteUserControl.Supports(model))
                spContent.Children.Add(new MiniDLPeriodicStrategyWriteUserControl());

            if (EnigmaGprsPrimaryClientNumberWriteUserControl.Supports(model))
                spContent.Children.Add(new EnigmaGprsPrimaryClientNumberWriteUserControl());

            if (PrimaryDataClientNumberWriteUserControl.Supports(model))
                spContent.Children.Add(new PrimaryDataClientNumberWriteUserControl());

            if (SMSMainClientNumberWriteUserControl.Supports(model))
                spContent.Children.Add(new SMSMainClientNumberWriteUserControl());

            if (SMSPostcardsClientNumberWriteUserControl.Supports(model))
                spContent.Children.Add(new SMSPostcardsClientNumberWriteUserControl());

            if (SMSAlarmsClientNumberWriteUserControl.Supports(model))
                spContent.Children.Add(new SMSAlarmsClientNumberWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsMiniDLSupported(model)
                || MiniDLAddressesSettingWriteUserControl.Supports(model)
                || MiniDLPeriodicStrategyWriteUserControl.Supports(model)
                || EnigmaGprsPrimaryClientNumberWriteUserControl.Supports(model)
                || PrimaryDataClientNumberWriteUserControl.Supports(model)
                || SMSMainClientNumberWriteUserControl.Supports(model)
                || SMSPostcardsClientNumberWriteUserControl.Supports(model)
                || SMSAlarmsClientNumberWriteUserControl.Supports(model); ;
        }
    }
}
