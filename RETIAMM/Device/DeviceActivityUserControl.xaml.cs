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
using System.Linq.Expressions;
using System.Collections;

namespace RETIAMM.Device
{
    /// <summary>
    /// Interaction logic for DeviceActivityUserControl.xaml
    /// </summary>
    public partial class DeviceActivityUserControl : UserControl
    {
        public DeviceActivityUserControl()
        {
            InitializeComponent();
        }

        public void AddContent(UIElement uiElement)
        {
            if (content.Children.Count == 1)
                content.Children.Insert(1, uiElement);
            else
                content.Children.Add(uiElement);
        }

        public void ClearContent()
        {
            for (int i = content.Children.Count - 1; i >= 1; i--)
            {
                content.Children.RemoveAt(i);
            }
        }

        public void HideConfigurationBox()
        {
            groupBoxImportConfiguration.Visibility = Visibility.Collapsed;
        }
        
        public bool WithVerticalScrollbar
        {
            get { return (bool)GetValue(WithVerticalScrollbarProperty); }
            set { SetValue(WithVerticalScrollbarProperty, value); }
        }

        public static readonly DependencyProperty WithVerticalScrollbarProperty =
            DependencyProperty.Register("WithVerticalScrollbar", typeof(bool), typeof(DeviceActivityUserControl), new PropertyMetadata(true));
    }
}