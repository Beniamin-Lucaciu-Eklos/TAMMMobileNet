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
    /// Interaction logic for SigilloHwSwitch11FiorentiniExplorerMiniUserControl.xaml
    /// </summary>
    public partial class SigilloHwSwitch11FiorentiniExplorerMiniReadUserControl : UserControl
    {
        public SigilloHwSwitch11FiorentiniExplorerMiniReadUserControl()
        {
            InitializeComponent();

            dialogInformation.OnClickedDialogInfo += DialogInformation_OnClickedDialogInfo;
        }

        private void DialogInformation_OnClickedDialogInfo(object sender, EventArgs e)
        {
            using (DialogViewModel vmDialog = new DialogViewModel(null, null, new SigilloHWSwitch11FiorentiniExplorerMiniDialogInfoUserControl()))
            {               
                WindowHelper.ShowDialog<DialogView, DialogViewModel>(vmDialog);
            }       
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsSigilloHwSwitch11FiorentiniExplorerMiniSupported(model);
        }
    }
}
