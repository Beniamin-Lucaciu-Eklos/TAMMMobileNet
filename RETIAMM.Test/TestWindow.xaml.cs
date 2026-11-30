#if (DEBUG)
using RETIAMM.BL.TimeLine;
using RETIAMM.Commands;
using RETIAMM.Device;
using RETIAMM.Device.Communication;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Views;
using RETIAMM.TimeLine;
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
using System.Windows.Threading;
using RETIAMM.CustomUI;

namespace RETIAMM
{
    /// <summary>
    /// Interaction logic for UCTestWindow.xaml
    /// </summary>
    public partial class TestWindow
    {
        public TestWindow()
        {
            InitializeComponent();

            //Window1 w = new Window1();
            //w.ShowDialog();
            //btnPracticePerform_Click(null, null);
            //btnCommTest_Click(null, null);
            //btnValveConfiguration_Click(null, null);
            //Dispatcher.BeginInvokeShutdown(System.Windows.Threading.DispatcherPriority.Loaded);        
        }

        private void btnDoSomethingWithTime_Click(object sender, RoutedEventArgs e)
        {
            //timeStartOfConventionalGasDay.UpdateLayout();
            MessageBoxEx.ShowError("Error Simple Extremely Dangerous", "Title","Addition Test sasdassssssssssssssss ssssssssssssssssssssssssssssssssdas asdasd as" + Environment.NewLine + "asdasdasdasdasdasdasdasdasdasdasd asdasdasda dsfsdfgsd gdfg adsfsdfasdfl sdafdas ");
        }
    }
}
#endif