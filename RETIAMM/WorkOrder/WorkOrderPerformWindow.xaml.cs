using RETIAMM.CustomUI;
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
using System.Windows.Shapes;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.MVVM.Views;
using RETIAMM.Common;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Extensions;

namespace RETIAMM.WorkOrder
{
    public partial class WorkOrderPerformWindow
    {
        public WorkOrderPerformWindow()
        {
            try
            {
                InitializeComponent();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!CloseRequestedByCode)
                e.Cancel = MessageBoxEx.ShowQuestion(ResourcesHelper.FindResourceString("ApplicationCloseQuestion"), ResourcesHelper.AppTitle) != MessageBoxResult.Yes;
        }
    }
}
