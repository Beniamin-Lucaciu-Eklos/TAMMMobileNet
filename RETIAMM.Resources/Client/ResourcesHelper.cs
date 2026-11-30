using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using WpfApplication = System.Windows.Application;

namespace RETIAMM.Resources.Client
{
    public static class ResourcesHelper
    {
        public static string FindResourceEnum<T>(T enumEntry)
        {
            return WpfApplication.Current.FindResource(enumEntry.ToString()).ToString();
        }

        public static string FindResourceString(string resourceKey)
        {
            return WpfApplication.Current.FindResource(resourceKey).ToString();
        }

        public static object FindResource(object resourceKey)
        {
            return WpfApplication.Current.FindResource(resourceKey);
        }

        public static T FindResourceAs<T>(string resourceKey) where T : class
        {
            return WpfApplication.Current.FindResource(resourceKey) as T;
        }
    }
}
