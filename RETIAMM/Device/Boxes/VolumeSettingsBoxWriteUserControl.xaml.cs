using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.Billing;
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
using RETIAMM.Device.Controls.Sigilli;
using RETIAMM.Helpers;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for VolumeSettingsBoxReadUserControl.xaml
    /// </summary>
    public partial class VolumeSettingsBoxWriteUserControl : UserControl
    {
        public VolumeSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public VolumeSettingsBoxWriteUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            if (SigilloHWTastoProgFiorentiniExplorerMiniReadUserControl.Supports(model)
                || SigilloHWTastoProgFiorentiniExplorerPlusReadUserControl.Supports(model)
                || SigilloHWTastoProgTecnosystemPitagoraReadUserControl.Supports(model)
                || SigilloHWEcorReadUserControl.Supports(model))
            {
                if (SigilloHWTastoProgFiorentiniExplorerMiniReadUserControl.Supports(model))
                {
                    var ucSigilloHWTastoProgFiorentiniExplorerMini = new SigilloHWTastoProgFiorentiniExplorerMiniReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHWTastoProgFiorentiniExplorerMini.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyBottomMargin");
                    
                    StackPanel spSigillo = new SigilloProgramStackPanel(ucSigilloHWTastoProgFiorentiniExplorerMini);
                    spContent.Children.Add(spSigillo);
                }

                if (SigilloHWTastoProgFiorentiniExplorerPlusReadUserControl.Supports(model))
                {
                    var ucSigilloHWTastoProgFiorentiniExplorerPlus = new SigilloHWTastoProgFiorentiniExplorerPlusReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHWTastoProgFiorentiniExplorerPlus.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyBottomMargin");

                    StackPanel spSigillo = new SigilloProgramStackPanel(ucSigilloHWTastoProgFiorentiniExplorerPlus);
                    spContent.Children.Add(spSigillo);
                }

                if (SigilloHWTastoProgTecnosystemPitagoraReadUserControl.Supports(model))
                {
                    var ucSigilloHWTastoProgTecnosystemPitagora = new SigilloHWTastoProgTecnosystemPitagoraReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHWTastoProgTecnosystemPitagora.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyBottomMargin");
                  
                    StackPanel spSigillo = new SigilloProgramStackPanel(ucSigilloHWTastoProgTecnosystemPitagora);
                    spContent.Children.Add(spSigillo);
                }

                if (SigilloHWEcorReadUserControl.Supports(model))
                {
                    var ucSigilloHWEcor = new SigilloHWEcorReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHWEcor.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyBottomMargin");

                    StackPanel spSigillo = new SigilloProgramStackPanel(ucSigilloHWEcor);
                    spContent.Children.Add(spSigillo);
                }
            }

            if (VMWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new VMWriteUserControl());
            }

            if (VBWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new VBWriteUserControl());
            }

            if (ClearVBVerrVbeWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new ClearVBVerrVbeWriteUserControl());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return VMWriteUserControl.Supports(model)
                    || VBWriteUserControl.Supports(model) 
                    || ClearVBVerrVbeWriteUserControl.Supports(model);
        }
    }
}
