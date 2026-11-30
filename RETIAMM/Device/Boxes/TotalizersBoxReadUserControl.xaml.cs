using RETIAMM.Contracts.Devices;
using RETIAMM.Device.Controls;
using RETIAMM.Device.Controls.AnalysisData;
using RETIAMM.Device.Controls.Billing;
using RETIAMM.Device.Controls.Statistics;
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
    /// Interaction logic for TotalizersBoxReadUserControl.xaml
    /// </summary>
    public partial class TotalizersBoxReadUserControl : UserControl
    {
        public TotalizersBoxReadUserControl()
        {
            InitializeComponent();
        }
        public TotalizersBoxReadUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if(QBReadUserControl.Supports(model))
                spContent.Children.Add(new QBReadUserControl());

            if(QMReadUserControl.Supports(model))
                spContent.Children.Add(new QMReadUserControl());

            if (VBReadUserControl.Supports(model))
                spContent.Children.Add(new VBReadUserControl());

            if (VMReadUserControl.Supports(model))
                spContent.Children.Add(new VMReadUserControl());

            if (VEReadUserControl.Supports(model))
                spContent.Children.Add(new VEReadUserControl());

            if (VMEReadUserControl.Supports(model))
                spContent.Children.Add(new VMEReadUserControl());           
        }

        public static bool Supports(IDeviceModel model)
        {
            return QBReadUserControl.Supports(model)
                || QMReadUserControl.Supports(model)
                || VBReadUserControl.Supports(model)
                || VMReadUserControl.Supports(model)
                || VEReadUserControl.Supports(model)
                || VMEReadUserControl.Supports(model);
        }
    }
}
