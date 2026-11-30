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

namespace RETIAMM.CustomUI.OpenFileDialog
{
    /// <summary>
    /// Interaction logic for OpenDialogView.xaml
    /// </summary>
    public partial class OpenDialogView
    {
        public OpenDialogView()
        {
            InitializeComponent();
        }

        public void AdjustDisplayPanels(bool showOnlyDirectories)
        {
            columnRootDirectory.Width = showOnlyDirectories ? new GridLength(1, GridUnitType.Star) : new GridLength(0.5, GridUnitType.Star);
            columnFilesDataGrid.Width = showOnlyDirectories ? GridLength.Auto : new GridLength(1, GridUnitType.Star);
            gridSeparator.Visibility = showOnlyDirectories ? Visibility.Collapsed : Visibility.Visible;
            filesDataGrid.Visibility = showOnlyDirectories ? Visibility.Collapsed : Visibility.Visible;
            gridExtraInfo.Visibility = showOnlyDirectories ? Visibility.Collapsed : Visibility.Visible;
        }
    }

    public static class OpenDialogViewHelper
    {
        public static readonly DependencyProperty ShowOnlyDirectoriesProperty = DependencyProperty.RegisterAttached("ShowOnlyDirectories",
            typeof(bool),
            typeof(OpenDialogViewHelper),
            new FrameworkPropertyMetadata(false, OnShowOnlyDirectoriesPropertyChanged)
        );

        public static void SetShowOnlyDirectories(UIElement element, bool value)
        {
            element.SetValue(ShowOnlyDirectoriesProperty, value);
        }
        public static bool GetShowOnlyDirectories(UIElement element)
        {
            return (bool)element.GetValue(ShowOnlyDirectoriesProperty);
        }

        private static void OnShowOnlyDirectoriesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var ucOpenDialogView = d as OpenDialogView;
            ucOpenDialogView.AdjustDisplayPanels((bool)e.NewValue);
        }
    }
}