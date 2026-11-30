using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using RETIAMM.Common.IValue;
using RETIAMM.MVVM.Helpers;

namespace RETIAMM.CustomUI
{
    /// <summary>
    /// Interaction logic for LabelWithComboxUserControl.xaml
    /// </summary>
    public partial class LabelWithComboxUserControl : UserControl
    {
        public const string CustomUIPrefixNamespaceFormat = "xmlns:customUI=\"clr-namespace:{0};assembly={1}\"";
        public const string LocalPrefixNamespaceFormat = "xmlns:local=\"clr-namespace:{0};assembly={1}\"";
        public const string ComboBoxDataContextBindingExpressionFormat = "{{local:ValueInfoBindingExtension Path={0}}}";
        public const string ItemsSourceBindingExpressionFormat = "{{Binding Path=Parent.{0}, UpdateSourceTrigger=PropertyChanged}}";
        public const string SelectedItemBindingExpression = "{Binding Path=Value, UpdateSourceTrigger=PropertyChanged}";
        public const string LabelWithComboxUserControlUserControlMarkupTemplateFormat = "<customUI:LabelWithComboxUserControl {0} />";
        public LabelWithComboxUserControl()
        {
            InitializeComponent();
        }

        public void CreateCombox(string dataBindingPropertyPath, string itemsSourcePropertyPath)
        {
            ComboBox comboBox = CreateComboBoxFromXaml(dataBindingPropertyPath, itemsSourcePropertyPath);
            comboBox.DisplayMemberPath = KVPair<string, string>.DisplayMemberPathValue;
            comboBox.Style = ResourcesHelper.FindResourceAs<Style>("DeviceUIPropertyEditComboStyle");
            LayoutContent.Children.Add(comboBox);
        }

        private ComboBox CreateComboBoxFromXaml(string dataBindingPropertyPath, string itemsSourcePropertyPath)
        {
            try
            {
                string defaultAppNamespace = typeof(App).Namespace;
                string localPrefixNamespace = string.Format(LocalPrefixNamespaceFormat, defaultAppNamespace, defaultAppNamespace);

                string xamlString = string.Format("<ComboBox DataContext=\"{0}\"" 
                    + " ItemsSource = \"{1}\""
                    + " SelectedItem =\"{2}\""
                    + " xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\""
                    +  " {3} />", 
                    string.Format(ComboBoxDataContextBindingExpressionFormat, dataBindingPropertyPath),
                    string.Format(ItemsSourceBindingExpressionFormat, itemsSourcePropertyPath), 
                    SelectedItemBindingExpression,
                    localPrefixNamespace);

                ComboBox comboBox = XamlHelper.CreateInstance<ComboBox>(xamlString);

                return comboBox;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void UserControl_GotFocus(object sender, RoutedEventArgs e)
        {
            if (IsFocused)
            {
                ComboBox comboBox = LayoutContent.Children.OfType<ComboBox>().FirstOrDefault();
                if (comboBox != null) comboBox.Focus();
            }
        }


        public static LabelWithComboxUserControl Create(string dataBindingPropertyPath, string itemsSourceBindingPropertyPath, string contentLabelText)
        {
            try
            {
                LabelWithComboxUserControl labelWithComboxUserControl = new LabelWithComboxUserControl();
                labelWithComboxUserControl.ContentLabel.Content = contentLabelText;
                labelWithComboxUserControl.CreateCombox(dataBindingPropertyPath, itemsSourceBindingPropertyPath);

                return labelWithComboxUserControl;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
    }
}
