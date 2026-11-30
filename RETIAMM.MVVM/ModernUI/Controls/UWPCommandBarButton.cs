using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace RETIAMM.MVVM.ModernUI.Controls
{
    public class UWPCommandBarButton : Button
    {
        public UWPCommandBarButton()
        {
        }

        public UWPCommandBarButton(Style style)
        {
            Style = style;
        }

        public Style ContainerStyle
        {
            get { return (Style)GetValue(ContainerStyleProperty); }
            set { SetValue(ContainerStyleProperty, value); }
        }

        public static readonly DependencyProperty ContainerStyleProperty =
            DependencyProperty.Register("ContainerStyle", typeof(Style), typeof(UWPCommandBarButton));

        public FontFamily ButtonFontFamily
        {
            get { return (FontFamily)GetValue(ButtonFontFamilyProperty); }
            set { SetValue(ButtonFontFamilyProperty, value); }
        }

        public static readonly DependencyProperty ButtonFontFamilyProperty =
            DependencyProperty.Register("ButtonFontFamily", typeof(FontFamily), typeof(UWPCommandBarButton));

        public Style LabelStyle
        {
            get { return (Style)GetValue(LabelStyleProperty); }
            set { SetValue(LabelStyleProperty, value); }
        }

        public static readonly DependencyProperty LabelStyleProperty =
            DependencyProperty.Register("LabelStyle", typeof(Style), typeof(UWPCommandBarButton));

        public string LabelContent
        {
            get { return (string)GetValue(LabelContentProperty); }
            set { SetValue(LabelContentProperty, value); }
        }

        public static readonly DependencyProperty LabelContentProperty =
            DependencyProperty.Register("LabelContent", typeof(string), typeof(UWPCommandBarButton));

        public SolidColorBrush FocusedBackground
        {
            get { return (SolidColorBrush)GetValue(FocusedBackgroundProperty); }
            set { SetValue(FocusedBackgroundProperty, value); }
        }

        public static readonly DependencyProperty FocusedBackgroundProperty =
            DependencyProperty.Register("FocusedBackground", typeof(SolidColorBrush), typeof(UWPCommandBarButton));
    }
}