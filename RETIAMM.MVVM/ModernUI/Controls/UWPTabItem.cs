using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RETIAMM.MVVM.ModernUI.Controls
{
    public class UWPTabItem : TabItem
    {
        public Brush HeaderLeftBorderBrush
        {
            get { return (Brush)GetValue(HeaderLeftBorderBrushProperty); }
            set { SetValue(HeaderLeftBorderBrushProperty, value); }
        }

        public static readonly DependencyProperty HeaderLeftBorderBrushProperty =
            DependencyProperty.Register("HeaderLeftBorderBrush", typeof(Brush), typeof(UWPTabItem), new PropertyMetadata(Brushes.Transparent));

        public Brush HeaderBackgroundSelectedBrush
        {
            get { return (Brush)GetValue(HeaderBackgroundSelectedBrushProperty); }
            set { SetValue(HeaderBackgroundSelectedBrushProperty, value); }
        }

        public static readonly DependencyProperty HeaderBackgroundSelectedBrushProperty =
            DependencyProperty.Register("HeaderBackgroundSelectedBrush", typeof(Brush), typeof(UWPTabItem), new PropertyMetadata(Brushes.Transparent));

        public Brush HeaderForegroundSelectedBrush
        {
            get { return (Brush)GetValue(HeaderForegroundSelectedBrushProperty); }
            set { SetValue(HeaderForegroundSelectedBrushProperty, value); }
        }

        public static readonly DependencyProperty HeaderForegroundSelectedBrushProperty =
            DependencyProperty.Register("HeaderForegroundSelectedBrush", typeof(Brush), typeof(UWPTabItem), new PropertyMetadata(Brushes.Transparent));
    }
}
