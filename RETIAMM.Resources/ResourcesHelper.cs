using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows;
using WpfApplication = System.Windows.Application;

namespace RETIAMM.Resources
{
    public static class ResourcesHelper
    {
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

        public static string GetLocalizedDBDescription<T>(System.Resources.ResourceManager resourceManager, T enumEntry)
        {
            return GetLocalizedDBDescription(resourceManager, enumEntry, null);
        }

        public static string GetLocalizedDBDescription<T>(System.Resources.ResourceManager resourceManager, T enumEntry, string tag)
        {
            string outputTag = string.IsNullOrWhiteSpace(tag) ? null : string.Format("_{0}", tag);
            string resourceName = string.Format("{0}_{1}{2}", typeof(T).Name, enumEntry.ToString(), outputTag);
            return resourceManager.GetString(resourceName, CultureInfo.CurrentCulture);
        }

        public static string GetResourceString(string resourceName)
        {
            return WpfApplication.Current.FindResource(resourceName).ToString();
        }
    }
}
