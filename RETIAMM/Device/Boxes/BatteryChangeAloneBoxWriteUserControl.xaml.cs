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
using RETIAMM.Contracts.Devices;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Device.Controls.Batteries;
using RETIAMM.Device.Controls;
using System.Windows.Controls.Primitives;
using RETIAMM.Device.Controls.Sigilli;

namespace RETIAMM.Device.Boxes
{
    /// <summary>
    /// Interaction logic for BatteryChangeAloneBoxWriteUserControl.xaml
    /// </summary>
    public partial class BatteryChangeAloneBoxWriteUserControl : UserControl
    {
        public BatteryChangeAloneBoxWriteUserControl()
        {
            InitializeComponent();
        }

        public BatteryChangeAloneBoxWriteUserControl(IDeviceModel model)
            : this()
        {
            spContent.Children.Clear();

            if (BatteryChangeCTRWriteUserControl.Supports(model))
            {
                UniformGrid uniformGrid = new UniformGrid { Columns = 2 };

                uniformGrid.Children.Add(new BatteryChangeCTRWriteUserControl(model));
                if (SigilloHWEcorReadUserControl.Supports(model))
                    uniformGrid.Children.Add(new SigilloHWEcorReadUserControl());

                spContent.Children.Add(uniformGrid);
            }

            if (BatteryChangeFiorentiniExplorerPlusReadUserControl.Supports(model))
                spContent.Children.Add(new BatteryChangeFiorentiniExplorerPlusReadUserControl());

            if (BatteryChangeFiorentiniExplorerMiniWriteUserControl.Supports(model))
                spContent.Children.Add(new BatteryChangeFiorentiniExplorerMiniWriteUserControl());

            if (BatteryChangeItronRF1sVGWriteUserControl.Supports(model))
                spContent.Children.Add(new BatteryChangeItronRF1sVGWriteUserControl());

            if (BatteryChangeMeterItaliaEcor4WriteUserControl.Supports(model))
                spContent.Children.Add(new BatteryChangeMeterItaliaEcor4WriteUserControl());
        }

        public static bool Supports(IDeviceModel model)
        {
            return BatteryChangeCTRWriteUserControl.Supports(model)
                || BatteryChangeFiorentiniExplorerPlusReadUserControl.Supports(model)
                || BatteryChangeFiorentiniExplorerMiniWriteUserControl.Supports(model)
                || BatteryChangeItronRF1sVGWriteUserControl.Supports(model)
                || BatteryChangeMeterItaliaEcor4WriteUserControl.Supports(model);
        }
    }
}