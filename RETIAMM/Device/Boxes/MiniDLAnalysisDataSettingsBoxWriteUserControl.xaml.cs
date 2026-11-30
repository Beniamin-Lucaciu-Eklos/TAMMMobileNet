using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.AnalysisData;
using RETIAMM.Device.Controls.Sigilli;
using RETIAMM.Helpers;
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

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for MiniDLAnalysisDataSettingsBoxWriteUserControl.xaml
    /// </summary>
    public partial class MiniDLAnalysisDataSettingsBoxWriteUserControl : UserControl
    {
        public MiniDLAnalysisDataSettingsBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public MiniDLAnalysisDataSettingsBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (SigilloHWTastoProgFiorentiniExplorerMiniReadUserControl.Supports(model))
            {
                var ucSigilloHWTastoProgFiorentiniExplorerMini = new SigilloHWTastoProgFiorentiniExplorerMiniReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                ucSigilloHWTastoProgFiorentiniExplorerMini.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyBottomMargin");

                StackPanel spSigillo = new SigilloProgramStackPanel(ucSigilloHWTastoProgFiorentiniExplorerMini);
                spContent.Children.Add(spSigillo);
            }

            if (TSWriteUserControl.Supports(model))
                spContent.Children.Add(new TSWriteUserControl());

            if (PSWriteUserControl.Supports(model))
                spContent.Children.Add(new PSWriteUserControl());

            if (THSWriteUserControl.Supports(model))
                spContent.Children.Add(new THSWriteUserControl());

            if (TGRWriteUserControl.Supports(model))
                spContent.Children.Add(new TGRWriteUserControl());

            if (PGRWriteUserControl.Supports(model))
                spContent.Children.Add(new PGRWriteUserControl());

            if (N2WriteUserControl.Supports(model))
                spContent.Children.Add(new N2WriteUserControl());

            if (CO2WriteUserControl.Supports(model))
                spContent.Children.Add(new CO2WriteUserControl());

            if (H2WriteUserControl.Supports(model))
                spContent.Children.Add(new H2WriteUserControl());

            if (COWriteUserControl.Supports(model))
                spContent.Children.Add(new COWriteUserControl());

            if (RHOSWriteUserControl.Supports(model))
                spContent.Children.Add(new RHOSWriteUserControl());

            if (HVWriteUserControl.Supports(model))
                spContent.Children.Add(new HVWriteUserControl());

            if (TDWriteUserControl.Supports(model))
                spContent.Children.Add(new TDWriteUserControl());

            if (PDWriteUserControl.Supports(model))
                spContent.Children.Add(new PDWriteUserControl());

            if (THWriteUserControl.Supports(model))
                spContent.Children.Add(new THWriteUserControl());

            if (GRGRWriteUserControl.Supports(model))
                spContent.Children.Add(new GRGRWriteUserControl());

            if (ZFormulaWriteUserControl.Supports(model))
                spContent.Children.Add(new ZFormulaWriteUserControl());

            if (ZSPWriteUserControl.Supports(model))
                spContent.Children.Add(new ZSPWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return TSWriteUserControl.Supports(model)
                || PSWriteUserControl.Supports(model)
                || THSWriteUserControl.Supports(model)
                || TGRWriteUserControl.Supports(model)
                || PGRWriteUserControl.Supports(model)
                || N2WriteUserControl.Supports(model)
                || CO2WriteUserControl.Supports(model)
                || H2WriteUserControl.Supports(model)
                || COWriteUserControl.Supports(model)
                || RHOSWriteUserControl.Supports(model)
                || HVWriteUserControl.Supports(model)
                || TDWriteUserControl.Supports(model)
                || PDWriteUserControl.Supports(model)
                || THWriteUserControl.Supports(model)
                || GRGRWriteUserControl.Supports(model)
                || ZFormulaWriteUserControl.Supports(model)
                || ZSPWriteUserControl.Supports(model);
        }
    }
}
