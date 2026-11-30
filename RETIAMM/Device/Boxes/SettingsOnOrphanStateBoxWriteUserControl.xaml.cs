using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.WakeUp;
using RETIAMM.MVVM.Helpers;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for SettingsOnOrphanStateBoxWriteUserControl.xaml
    /// </summary>
    public partial class SettingsOnOrphanStateBoxWriteUserControl : UserControl
    {
        public SettingsOnOrphanStateBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public SettingsOnOrphanStateBoxWriteUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            UnitsPushSchedulerStrategiesWriteControl ucUnitsPushSchedulerStrategies = new UnitsPushSchedulerStrategiesWriteControl();
            ucUnitsPushSchedulerStrategies.SetBinding(UnitsPushSchedulerStrategiesWriteControl.DataContextProperty, "SettingsOnOrphanStateSchedulerStrategies");
            spContent.Children.Add(ucUnitsPushSchedulerStrategies);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPushSettingsOnOrphanStateSupported(model);
        }
    }
}