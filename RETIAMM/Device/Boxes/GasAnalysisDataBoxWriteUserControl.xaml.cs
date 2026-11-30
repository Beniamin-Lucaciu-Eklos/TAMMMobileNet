using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls.AnalysisData;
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
    /// Interaction logic for GasAnalysisDataBoxWriteUserControl.xaml
    /// </summary>
    public partial class GasAnalysisDataBoxWriteUserControl : UserControl
    {
        public GasAnalysisDataBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public GasAnalysisDataBoxWriteUserControl(IDeviceModel model)
         : this()
        {
            spContent.Children.Clear();

            if (CO2CTRWriteUserControl.Supports(model))
                spContent.Children.Add(new CO2CTRWriteUserControl());

            if (H2CTRWriteUserControl.Supports(model))
                spContent.Children.Add(new H2CTRWriteUserControl());

            if (PCSCTRWriteUserControl.Supports(model))
                spContent.Children.Add(new PCSCTRWriteUserControl());

            if (DGasCTRWriteUserControl.Supports(model))
                spContent.Children.Add(new DGasCTRWriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return CO2CTRWriteUserControl.Supports(model)
                || H2CTRWriteUserControl.Supports(model)
                || PCSCTRWriteUserControl.Supports(model)
                || DGasCTRWriteUserControl.Supports(model);
        }
    }
}
