using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;

namespace RETIAMM.MVVM.ModernUI.Controls.Helper.Helpers
{
    public static class TreeViewItemHelper
    {
        public static bool GetBringIsSelectedToView(TreeViewItem obj)
        {
            return (bool)obj.GetValue(BringIsSelectedToViewProperty);
        }

        public static void SetBringIsSelectedToView(TreeViewItem obj, bool value)
        {
            obj.SetValue(BringIsSelectedToViewProperty, value);
        }

        public static readonly DependencyProperty BringIsSelectedToViewProperty =
            DependencyProperty.RegisterAttached("BringIsSelectedToView", typeof(bool),
            typeof(TreeViewItemHelper),
            new UIPropertyMetadata(false, OnBringIsSelectedToViewPropertyWhenSelectedChanged));

        private static void OnBringIsSelectedToViewPropertyWhenSelectedChanged(DependencyObject depObj, DependencyPropertyChangedEventArgs e)
        {
            TreeViewItem item = depObj as TreeViewItem;
            if (item == null)
                return;

            if (e.NewValue is bool == false)
                return;

            if ((bool)e.NewValue)
                item.Selected += OnTreeViewItemSelected;
            else
                item.Selected -= OnTreeViewItemSelected;
        }

        private static void OnTreeViewItemSelected(object sender, RoutedEventArgs e)
        {
            if (!Object.ReferenceEquals(sender, e.OriginalSource))
                return;

            TreeViewItem item = e.OriginalSource as TreeViewItem;
            if (item != null)
                item.BringIntoView();
        }
    }
}
