using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.WakeUp;
using System.Windows.Controls;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for SettingsOnOpenedValveBoxWriteUserControl.xaml
    /// </summary>
    public partial class SettingsOnOpenedValveBoxWriteUserControl : UserControl
    {
        public SettingsOnOpenedValveBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public SettingsOnOpenedValveBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            UnitsPushSchedulerStrategiesWriteControl ucUnitsPushSchedulerStrategies = new UnitsPushSchedulerStrategiesWriteControl();
            ucUnitsPushSchedulerStrategies.SetBinding(UnitsPushSchedulerStrategiesWriteControl.DataContextProperty, "SettingsOnOpenedValveSchedulerStrategies");
            spContent.Children.Add(ucUnitsPushSchedulerStrategies);
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPushSettingsOnOpenedValveSupported(model);
        }
    }
}