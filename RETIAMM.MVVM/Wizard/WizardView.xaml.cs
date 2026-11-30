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

namespace RETIAMM.MVVM.Wizard
{
    /// <summary>
    /// Interaction logic for WizardView.xaml
    /// </summary>
    public partial class WizardView : UserControl
    {
        public static readonly double DefaultStepWidth = 200;
        public WizardView()
        {
            InitializeComponent();
        }

        public double StepWidth
        {
            get { return (double)GetValue(StepWidthProperty); }
            set { SetValue(StepWidthProperty, value); }
        }

        public static readonly DependencyProperty StepWidthProperty =
            DependencyProperty.Register("StepWidth", typeof(double), typeof(WizardView), new PropertyMetadata(DefaultStepWidth));
    }
}
