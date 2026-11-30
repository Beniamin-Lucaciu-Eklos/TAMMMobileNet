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

namespace RETIAMM.Device.Controls
{
    /// <summary>
    /// Interaction logic for DialogInfoReadUserControl.xaml
    /// </summary>
    public partial class DialogInfoReadUserControl : UserControl
    {
        public event EventHandler OnClickedDialogInfo;

        public DialogInfoReadUserControl()
        {
            InitializeComponent();

            customInfoClick.MouseDown += CustomInfoClick_MouseDown;
        }

        private void CustomInfoClick_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed)
            {
                RaiseOnClickedDialogInfo();
            }
        }

        private void RaiseOnClickedDialogInfo()
        {
            var handler = OnClickedDialogInfo;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
