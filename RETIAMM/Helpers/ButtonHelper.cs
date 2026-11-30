using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace RETIAMM.Helpers
{
    public static class ButtonHelper
    {
        public static Button Create(string contentResourceKey, string styleResourceKey, object inheritDataContext, PropertyPath mapPropertyPath)
        {
            Button button = new Button()
            {
                Content = ResourcesHelper.FindResourceString(contentResourceKey),
                Style = ResourcesHelper.FindResourceAs<Style>(styleResourceKey)
            };

            Binding binding = new Binding();
            binding.Source = inheritDataContext;
            binding.Path = mapPropertyPath;

            button.SetBinding(System.Windows.Controls.Primitives.ButtonBase.CommandProperty, binding);
            return button;
        }
    }
}
