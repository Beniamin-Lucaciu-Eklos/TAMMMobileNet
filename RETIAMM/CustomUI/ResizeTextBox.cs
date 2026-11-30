using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.Windows.Media;

namespace RETIAMM.CustomUI
{
    public class ResizeTextBox : TextBox
    {
        public string LabelText
        {
            get { return (string)GetValue(LabelTextProperty); }
            set { SetValue(LabelTextProperty, value); }
        }

        // Using a DependencyProperty as the backing store for LabelText.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty LabelTextProperty =
            DependencyProperty.Register("LabelText", typeof(string), typeof(ResizeTextBox), new UIPropertyMetadata(string.Empty));

        public Brush LabelTextColor
        {
            get { return (Brush)GetValue(LabelTextColorProperty); }
            set { SetValue(LabelTextColorProperty, value); }
        }

        // Using a DependencyProperty as the backing store for LabelTextColor.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty LabelTextColorProperty =
            DependencyProperty.Register("LabelTextColor", typeof(Brush), typeof(ResizeTextBox));        
        
        static ResizeTextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ResizeTextBox), new FrameworkPropertyMetadata(typeof(ResizeTextBox)));
        }
    }
}
