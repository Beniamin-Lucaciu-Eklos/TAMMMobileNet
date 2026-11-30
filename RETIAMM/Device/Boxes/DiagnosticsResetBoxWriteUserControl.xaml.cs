using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.Readings;
using RETIAMM.Device.Controls.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RETIAMM.Device.Controls.Sigilli;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for DiagnosticsResetBoxWriteUserControl.xaml
    /// </summary>
    public partial class DiagnosticsResetBoxWriteUserControl : UserControl
    {
        public DiagnosticsResetBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public DiagnosticsResetBoxWriteUserControl(IDeviceModel model) : this()
        {
            spContent.Children.Clear();

            if (MetrologicalLogResetWriteUserControl.Supports(model))
            {
                StackPanel horizontalStackPanel = new StackPanel { Orientation = Orientation.Horizontal }; 
                horizontalStackPanel.Children.Add(new MetrologicalLogResetWriteUserControl() { HorizontalAlignment = HorizontalAlignment.Left });

                if (SigilloHWEcorReadUserControl.Supports(model))
                {
                    var ucSigilloHWEcor = new SigilloHWEcorReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHWEcor.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyLeftMargin");
                    horizontalStackPanel.Children.Add(ucSigilloHWEcor);
                }

                if (SigilloHwSwitch11FiorentiniExplorerPlusUserControl.Supports(model))
                {
                    var ucSigilloHwSwitch11FiorentiniExplorerPlus = new SigilloHwSwitch11FiorentiniExplorerPlusUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHwSwitch11FiorentiniExplorerPlus.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyLeftMargin");
                    horizontalStackPanel.Children.Add(ucSigilloHwSwitch11FiorentiniExplorerPlus);
                }

                if (SigilloHwSwitch11FiorentiniExplorerMiniReadUserControl.Supports(model))
                {
                    var ucSigilloHwSwitch11FiorentiniExplorerMini = new SigilloHwSwitch11FiorentiniExplorerMiniReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHwSwitch11FiorentiniExplorerMini.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyLeftMargin");
                    horizontalStackPanel.Children.Add(ucSigilloHwSwitch11FiorentiniExplorerMini);
                }

                if (SigilloHWTastoProgTecnosystemPitagoraReadUserControl.Supports(model))
                {
                    var ucSigilloHWTastoProgTecnosystemPitagora = new SigilloHWTastoProgTecnosystemPitagoraReadUserControl() { HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Center };
                    ucSigilloHWTastoProgTecnosystemPitagora.Margin = (Thickness)ResourcesHelper.FindResource("UWPOnlyLeftMargin");
                    horizontalStackPanel.Children.Add(ucSigilloHWTastoProgTecnosystemPitagora);
                }

                spContent.Children.Add(horizontalStackPanel);
            }

            if (EventLogBookResetWriteUserControl.Supports(model))
                spContent.Children.Add(new EventLogBookResetWriteUserControl());

            if (NotEnrolledListResetWriteUserControl.Supports(model))
                spContent.Children.Add(new NotEnrolledListResetWriteUserControl());

            if (EnrolledListResetWriteUserControl.Supports(model))
                spContent.Children.Add(new EnrolledListResetWriteUserControl());

            if (WhiteListResetWriteUserControl.Supports(model))
                spContent.Children.Add(new WhiteListResetWriteUserControl());

            if (BlackListResetWriteUserControl.Supports(model))
                spContent.Children.Add(new BlackListResetWriteUserControl());

            if (ResetCurrentDiagnosticWriteUserControl.Supports(model))
            {
                spContent.Children.Add(new ResetCurrentDiagnosticWriteUserControl());
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return ResetCurrentDiagnosticWriteUserControl.Supports(model)
                    || MetrologicalLogResetWriteUserControl.Supports(model)
                    || EventLogBookResetWriteUserControl.Supports(model)
                    || NotEnrolledListResetWriteUserControl.Supports(model)
                    || EnrolledListResetWriteUserControl.Supports(model)
                    || WhiteListResetWriteUserControl.Supports(model)
                    || BlackListResetWriteUserControl.Supports(model);
        }
    }
}
