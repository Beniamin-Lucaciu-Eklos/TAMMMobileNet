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
using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common;
using RETIAMM.CustomUI;

namespace RETIAMM.Device.Controls.WakeUp
{
    /// <summary>
    /// Interaction logic for WakeUpsWriteControl.xaml
    /// </summary>
    public partial class WakeUpsWriteControl : UserControl
    {
        public WakeUpsWriteControl()
        {
            InitializeComponent();
        }

        public WakeUpsWriteControl(IDeviceModel model) : this()
        {
            try
            {
                spContent.Children.Clear();

                if (WakeUp1WriteUserControl.Supports(model))
                    spContent.Children.Add(new WakeUp1WriteUserControl());

                if (WakeUp2WriteUserControl.Supports(model))
                    spContent.Children.Add(new WakeUp2WriteUserControl());

                if (WakeUp3WriteUserControl.Supports(model))
                    spContent.Children.Add(new WakeUp3WriteUserControl());

                if (WakeUp4WriteUserControl.Supports(model))
                    spContent.Children.Add(new WakeUp4WriteUserControl());

                if (WakeUp5WriteUserControl.Supports(model))
                    spContent.Children.Add(new WakeUp5WriteUserControl());
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public static bool Supports(IDeviceModel model)
        {
            return WakeUp1WriteUserControl.Supports(model)
                || WakeUp2WriteUserControl.Supports(model)
                || WakeUp3WriteUserControl.Supports(model)
                || WakeUp4WriteUserControl.Supports(model)
                || WakeUp5WriteUserControl.Supports(model);
        }
    }
}