using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RETIAMM.MVVM.ModernUI.Controls
{
    public class UWPTabControl : TabControl
    {
        public Brush HeaderLeftBorderBrush
        {
            get { return (Brush)GetValue(HeaderLeftBorderBrushProperty); }
            set { SetValue(HeaderLeftBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty HeaderLeftBorderBrushProperty =
            DependencyProperty.Register("HeaderLeftBorderBrush", typeof(Brush), typeof(UWPTabControl), new PropertyMetadata(Brushes.Transparent));

        public Brush HeaderBackgroundBrush
        {
            get { return (Brush)GetValue(HeaderBackgroundBrushProperty); }
            set { SetValue(HeaderBackgroundBrushProperty, value); }
        }

        public static readonly DependencyProperty HeaderBackgroundBrushProperty =
            DependencyProperty.Register("HeaderBackgroundBrush", typeof(Brush), typeof(UWPTabControl), new PropertyMetadata(Brushes.Transparent));

        public Brush ContentBorderBrush
        {
            get { return (Brush)GetValue(ContentBorderBrushProperty); }
            set { SetValue(ContentBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty ContentBorderBrushProperty =
            DependencyProperty.Register("ContentBorderBrush", typeof(Brush), typeof(UWPTabControl), new PropertyMetadata(Brushes.Transparent));

        public Thickness ContentPadding
        {
            get { return (Thickness)GetValue(ContentPaddingProperty); }
            set { SetValue(ContentPaddingProperty, value); }
        }

        public static readonly DependencyProperty ContentPaddingProperty =
            DependencyProperty.Register("ContentPadding", typeof(Thickness), typeof(UWPTabControl), new PropertyMetadata(new Thickness()));
    }
}