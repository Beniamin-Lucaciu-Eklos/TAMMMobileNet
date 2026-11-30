using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Interactivity;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.MVVM.ModernUI.Behaviors
{
    public class MeasureElementBasedOnStackPanelBehavior : Behavior<FrameworkElement>
    {
        public StackPanel Content
        {
            get { return (StackPanel)GetValue(ContentProperty); }
            set { SetValue(ContentProperty, value); }
        }
        // Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty ContentProperty =
            DependencyProperty.Register("Content", typeof(StackPanel), typeof(MeasureElementBasedOnStackPanelBehavior), new UIPropertyMetadata(null));

        protected override void OnAttached()
        {
            base.OnAttached();

            AssociatedObject.Loaded += AssociatedObject_Loaded;
        }

        private void AssociatedObject_Loaded(object sender, RoutedEventArgs e)
        {
            Content.SizeChanged += Content_SizeChanged;
        }

        private void Content_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            ScrollViewer mainScrollViewer = Content.Parent as ScrollViewer;
            //if (e.HeightChanged)                
            //    AssociatedObject.Width = mainScrollViewer.ActualWidth;

            System.Diagnostics.Debug.WriteLine(string.Format("Desire width:{0}  height:{1}",mainScrollViewer.DesiredSize.Width, mainScrollViewer.DesiredSize.Height));
            System.Diagnostics.Debug.WriteLine(string.Format("Render width:{0}  height:{1}", mainScrollViewer.RenderSize.Width, mainScrollViewer.RenderSize.Height));
        }

        protected override void OnDetaching()
        {
            base.OnDetaching();
            AssociatedObject.Loaded -= AssociatedObject_Loaded;
            Content.SizeChanged -= Content_SizeChanged;
        }
    }
}
