using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using DBEnum;
using RETIAMM.MVVM.Helpers;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Views;
using RETIAMM.Common;

namespace RETIAMM.Device.Communication
{
    public partial class ProtocolSelectorWindow
    {
        public ProtocolSelectorWindow()
        {
            InitializeComponent();
        }

        private void btnSelect_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (Validation.GetErrors(cmbProtocols).Count == 0)
                    DialogResult = true;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
