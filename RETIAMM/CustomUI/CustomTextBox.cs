using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace RETIAMM.CustomUI
{
    public class CustomErrorTextBox : TextBox
    {
        public static DependencyProperty IsDirtyEnabledProperty = DependencyProperty.RegisterAttached("IsDirtyEnabled",
              typeof(bool), typeof(CustomErrorTextBox), new PropertyMetadata(false, OnIsDirtyEnabledChanged));
        public static bool GetIsDirtyEnabled(TextBox target) { return (bool)target.GetValue(IsDirtyEnabledProperty); }
        public static void SetIsDirtyEnabled(TextBox target, bool value) { target.SetValue(IsDirtyEnabledProperty, value); }

        public static DependencyProperty ShowErrorTemplateProperty = DependencyProperty.RegisterAttached("ShowErrorTemplate",
                 typeof(bool), typeof(CustomErrorTextBox), new PropertyMetadata(false));
        public static bool GetShowErrorTemplate(TextBox target) { return (bool)target.GetValue(ShowErrorTemplateProperty); }
        public static void SetShowErrorTemplate(TextBox target, bool value) { target.SetValue(ShowErrorTemplateProperty, value); }

        private static void OnIsDirtyEnabledChanged(DependencyObject dependencyObject, DependencyPropertyChangedEventArgs args)
        {
            TextBox controlWithValidation = (TextBox)dependencyObject;
            if (controlWithValidation != null)
            {
                controlWithValidation.LostFocus += (s, e) =>
                {
                    if ((bool)controlWithValidation.GetValue(ShowErrorTemplateProperty) == false)
                    {
                        controlWithValidation.SetValue(ShowErrorTemplateProperty, true);
                    }
                };
            }
        }
    }
}
