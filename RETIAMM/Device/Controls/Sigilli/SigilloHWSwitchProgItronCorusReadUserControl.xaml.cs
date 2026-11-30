using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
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

namespace RETIAMM.Device.Controls.Sigilli
{
    /// <summary>
    /// Interaction logic for SigilloHWSwitchProgItronCorusUserControl.xaml
    /// </summary>
    public partial class SigilloHWSwitchProgItronCorusReadUserControl : UserControl
    {
        public SigilloHWSwitchProgItronCorusReadUserControl()
        {
            InitializeComponent();

            dialogInformation.OnClickedDialogInfo += DialogInformation_OnClickedDialogInfo;
        }

        private void DialogInformation_OnClickedDialogInfo(object sender, EventArgs e)
        {
            MessageBoxEx.ShowInformation(ResourcesHelper.FindResourceString("ItronCorusSwitchEventiPremessa"), null, ResourcesHelper.FindResourceString("ItronCorusSwitchProgrammazioneAttivazione"));
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsSigilloHWSwitchProgItronCorusSupported(model);
        }
    }
}
