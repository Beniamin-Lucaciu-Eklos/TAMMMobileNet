using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Shapes;
using System.Windows.Markup;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;

namespace RETIAMM.Dictionaries
{
    public partial class RETIAMMDictionary : ResourceDictionary
    {
        public RETIAMMDictionary()
        {
            InitializeComponent();
        }

        public static void Compose(string culture)
        {
            ComposeDictionariesByCulture(culture);         
        }

        private static void ComposeDictionariesByCulture(string culture)
        {
            RemoveDictionariesContainingInSource("StringDictionary.");
    
            ResourceDictionary cultureDependantDictionary = new ResourceDictionary();
            cultureDependantDictionary.Source = new Uri("pack://application:,,,/RETIAMM.Resources;component/Client/StringDictionary." + culture + ".xaml", UriKind.Absolute);
            Application.Current.Resources.MergedDictionaries.Add(cultureDependantDictionary);
        }

        private static void RemoveDictionariesContainingInSource(string keyword)
        {
            ResourceDictionary[] foundItems = Application.Current.Resources.MergedDictionaries.Where(x => x.Source.ToString().Contains(keyword)).ToArray();
            foundItems.Each(d => Application.Current.Resources.MergedDictionaries.Remove(d));
        }
    }
}