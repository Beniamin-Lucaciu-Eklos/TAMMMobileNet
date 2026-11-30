using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Interactivity;
using System.Windows.Controls;
using System.Windows;
using RETIAMM.MVVM.Helpers;
using System.Windows.Media;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public class GroupBoxBehavior : Behavior<GroupBox>
    {
        public StackPanel ChildStackPanel
        {
            get { return (StackPanel)GetValue(ChildStackPanelProperty); }
            set { SetValue(ChildStackPanelProperty, value); }
        }

        // Using a DependencyProperty as the backing store for ChildStackPanel.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ChildStackPanelProperty =
            DependencyProperty.Register("ChildStackPanel", typeof(StackPanel), typeof(GroupBoxBehavior), new UIPropertyMetadata(null));

        protected override void OnAttached()
        {
            base.OnAttached();

            AssociatedObject.Loaded += AssociatedObject_Loaded;
        }

        private void AssociatedObject_Loaded(object sender, RoutedEventArgs e)
        {
            if (ChildStackPanel != null)
                ChildStackPanel.LayoutUpdated += ChildStackPanel_LayoutUpdated;
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();

            AssociatedObject.Loaded -= AssociatedObject_Loaded;
            if (ChildStackPanel != null)
                ChildStackPanel.LayoutUpdated -= ChildStackPanel_LayoutUpdated;
        }

        private void ChildStackPanel_LayoutUpdated(object sender, EventArgs e)
        {
            IEnumerable<StackPanel> childPanels = UIHelper.GetLogicalChildCollection<StackPanel>(ChildStackPanel);
            bool anyVisibleChild = childPanels.Any(x => x.Visibility == System.Windows.Visibility.Visible);

            AssociatedObject.Visibility = anyVisibleChild ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
