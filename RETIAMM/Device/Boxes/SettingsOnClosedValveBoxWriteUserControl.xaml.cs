using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.WakeUp;
using System.Windows.Controls;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for SettingsOnClosedValveBoxWriteUserControl.xaml
    /// </summary>
    public partial class SettingsOnClosedValveBoxWriteUserControl : UserControl
    {
        public SettingsOnClosedValveBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public SettingsOnClosedValveBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            UnitsPushSchedulerStrategiesWriteControl ucUnitsPushSchedulerStrategies = new UnitsPushSchedulerStrategiesWriteControl();
            ucUnitsPushSchedulerStrategies.SetBinding(UnitsPushSchedulerStrategiesWriteControl.DataContextProperty, "SettingsOnClosedValveSchedulerStrategies");
            spContent.Children.Add(ucUnitsPushSchedulerStrategies);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPushSettingsOnClosedValveSupported(model);
        }
    }
}