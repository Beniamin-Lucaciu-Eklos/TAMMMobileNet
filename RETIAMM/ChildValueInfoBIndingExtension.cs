using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;

namespace RETIAMM
{
    public class ChildValueInfoBindingExtension : ValueInfoBindingExtension
    {
        protected override void AttachUIElementDataContextValidationProxy(FrameworkElement uiElement)
        {
            string childElementName = GetChildElementName(uiElement);
            FrameworkElement childUIElement = uiElement.FindName(childElementName) as FrameworkElement;

            AttachUIElementDataContextValidationProxyCore(childUIElement);
        }

        public static readonly DependencyProperty ChildElementNameProperty =
            DependencyProperty.RegisterAttached("ChildElementName", typeof(string), typeof(ChildValueInfoBindingExtension),
            new PropertyMetadata(null));

        public static string GetChildElementName(DependencyObject d)
        {
            return (string)d.GetValue(ChildElementNameProperty);
        }

        public static void SetChildElementName(DependencyObject d, string value)
        {
            d.SetValue(ChildElementNameProperty, value);
        }
    }
}
