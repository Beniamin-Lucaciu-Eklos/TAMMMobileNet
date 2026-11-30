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
using RETIAMM.BL.Services;
using RETIAMM.MVVM.Commands;
using RETIAMM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Views;

namespace RETIAMM.Security
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow
    {
        public LoginWindow()
        {
            InitializeComponent();
        }
    }
}
