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
    /// Interaction logic for SigilloHWTastoProgFiorentiniExplorerPlusReadUserControl.xaml
    /// </summary>
    public partial class SigilloHWTastoProgFiorentiniExplorerPlusReadUserControl : UserControl
    {
        public SigilloHWTastoProgFiorentiniExplorerPlusReadUserControl()
        {
            InitializeComponent();

            dialogInformation.OnClickedDialogInfo += DialogInformation_OnClickedDialogInfo;
        }

        private void DialogInformation_OnClickedDialogInfo(object sender, EventArgs e)
        {
            using (DialogViewModel vmDialog = new DialogViewModel(null, null, new SigilloHWTastoProgFiorentiniExplorerPlusDialogInfoUserControl()))
            {
                WindowHelper.ShowDialog<DialogView, DialogViewModel>(vmDialog);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsSigilloHWTastoProgFiorentiniExplorerPlusSupported(model);
        }
    }
}
