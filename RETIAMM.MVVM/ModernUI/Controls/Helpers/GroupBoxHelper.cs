using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace RETIAMM.MVVM.ModernUI.Controls.Helpers
{
    public static class GroupBoxHelper
    {
        public static readonly DependencyProperty HeaderForegroundProperty =
            DependencyProperty.RegisterAttached("HeaderForeground", typeof(Brush), typeof(GroupBoxHelper), new UIPropertyMetadata(Brushes.White));

        [AttachedPropertyBrowsableForType(typeof(GroupBox))]
        public static Brush GetHeaderForeground(UIElement element)
        {
            return (Brush)element.GetValue(HeaderForegroundProperty);
        }

        public static void SetHeaderForeground(UIElement element, Brush value)
        {
            element.SetValue(HeaderForegroundProperty, value);
        }

        public static ImageSource GetHeaderImage(DependencyObject obj)
        {
            return (ImageSource)obj.GetValue(HeaderImageProperty);
        }

        public static void SetHeaderImage(DependencyObject obj, ImageSource value)
        {
            obj.SetValue(HeaderImageProperty, value);
        }

        public static readonly DependencyProperty HeaderImageProperty =
            DependencyProperty.RegisterAttached("HeaderImage", typeof(ImageSource), typeof(GroupBoxHelper), new UIPropertyMetadata(null, HeaderImageChanged));

        private static void HeaderImageChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            SetHeaderImage(d, (ImageSource)e.NewValue);
        }
    }
}
