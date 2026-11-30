using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using RETIAMM.Device;
using RETIAMM.MVVM.Helpers;
using System.ServiceModel;
using RETIAMM.BL.Services;
using RETIAMM.BL.Security;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Views;

namespace RETIAMM.Configuration
{
    public partial class ConfigurationWindow
    {
        public ConfigurationWindow()
        {
            Mouse.OverrideCursor = Cursors.Wait;
            InitializeComponent();
            Loaded += new RoutedEventHandler(ConfigurationWindow_Loaded);
        }

        private void ConfigurationWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Mouse.OverrideCursor = Cursors.Arrow;
        }
    }
}
