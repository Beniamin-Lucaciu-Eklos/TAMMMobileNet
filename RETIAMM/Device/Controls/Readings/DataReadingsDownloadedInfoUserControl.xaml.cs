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
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Controls.Readings
{
    /// <summary>
    /// Interaction logic for DataReadingsDownloadedInfoUserControl.xaml
    /// </summary>
    public partial class DataReadingsDownloadedInfoUserControl : UserControl
    {
        public DataReadingsDownloadedInfoUserControl()
        {
            InitializeComponent();
            LayoutContent.DataContext = this;
        }

        public SolidColorBrush BackgroundCircleSolidBrush
        {
            get { return (SolidColorBrush)GetValue(BackgroundCircleSolidBrushProperty); }
            set { SetValue(BackgroundCircleSolidBrushProperty, value); }
        }

        // Using a DependencyProperty as the backing store for BackgroundCircleSolidBrush.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty BackgroundCircleSolidBrushProperty =
            DependencyProperty.Register("BackgroundCircleSolidBrush", typeof(SolidColorBrush), typeof(DataReadingsDownloadedInfoUserControl), new FrameworkPropertyMetadata(new SolidColorBrush(Colors.White), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public ICommand RunCommand
        {
            get { return (ICommand)GetValue(RunCommandProperty); }
            set { SetValue(RunCommandProperty, value); }
        }

        // Using a DependencyProperty as the backing store for RunCommand.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty RunCommandProperty =
            DependencyProperty.Register("RunCommand", typeof(ICommand), typeof(DataReadingsDownloadedInfoUserControl), new PropertyMetadata(null));

        public string SymbolValue
        {
            get { return (string)GetValue(SymbolValueProperty); }
            set { SetValue(SymbolValueProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SymbolValue.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SymbolValueProperty =
            DependencyProperty.Register("SymbolValue", typeof(string), typeof(DataReadingsDownloadedInfoUserControl), new PropertyMetadata(null));


        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Title.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register("Title", typeof(string), typeof(DataReadingsDownloadedInfoUserControl), new PropertyMetadata(null));

        public string SubTitle
        {
            get { return (string)GetValue(SubTitleProperty); }
            set { SetValue(SubTitleProperty, value); }
        }

        // Using a DependencyProperty as the backing store for SubTitle.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty SubTitleProperty =
            DependencyProperty.Register("SubTitle", typeof(string), typeof(DataReadingsDownloadedInfoUserControl), new PropertyMetadata(null));

        public bool ShowSearch
        {
            get { return (bool)GetValue(ShowSearchProperty); }
            set { SetValue(ShowSearchProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ShowSearch.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ShowSearchProperty =
            DependencyProperty.Register("ShowSearch", typeof(bool), typeof(DataReadingsDownloadedInfoUserControl), new PropertyMetadata(false));

    }
}
