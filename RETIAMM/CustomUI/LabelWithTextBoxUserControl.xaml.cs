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
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Extensions;
using System.Windows.Interactivity;
using System.Windows.Markup;
using RETIAMM.MVVM.Bindings;
using System.IO;
using System.Xaml;
using RETIAMM.Device;
using DBEnum;

namespace RETIAMM.CustomUI
{
    /// <summary>
    /// Interaction logic for LabelWithTextBoxUserControl.xaml
    /// </summary>
    public partial class LabelWithTextBoxUserControl : UserControl
    {
        public const string CustomUIPrefixNamespaceFormat = "xmlns:customUI=\"clr-namespace:{0};assembly={1}\"";
        public const string LocalPrefixNamespaceFormat = "xmlns:local=\"clr-namespace:{0};assembly={1}\"";
        public const string DevicePrefixNamespaceFormat = "xmlns:device=\"clr-namespace:{0};assembly={1}\"";
        public const string LabelWithTextBoxUserControlMarkupTemplateFormat = "<customUI:LabelWithTextBoxUserControl DataContext=\"{{{0}}}\" {1} {2}/>";
        public const string LabelWithTextBoxDataContextBindingFormat = "local:ChildValueInfoBindingExtension Path={0}, UpdateSourceTrigger=PropertyChanged";
        public const string LabelWithTextBoxBehaviorDataContextBindingFormat = "device:DeviceBinding Path={0}";
        public const string DeviceNamespace = "RETIAMM.Device";

        public LabelWithTextBoxUserControl()
        {
            InitializeComponent();
        }

        public string TopLabelCaptionText
        {
            get { return (string)GetValue(TopLabelCaptionTextProperty); }
            set { SetValue(TopLabelCaptionTextProperty, value); }
        }

        // Using a DependencyProperty as the backing store for LabelCaption.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty TopLabelCaptionTextProperty =
            DependencyProperty.Register("TopLabelCaptionText", typeof(string), typeof(LabelWithTextBoxUserControl), new PropertyMetadata(null, TopLabelCaptionTextPropertyChanged));

        private static void TopLabelCaptionTextPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            LabelWithTextBoxUserControl currentControlInstance = (LabelWithTextBoxUserControl)d;

            currentControlInstance.CaptionLabel.Content = e.NewValue as string;
        }

        public bool IsReadOnlyTextBox
        {
            get { return (bool)GetValue(IsReadOnlyTextBoxProperty); }
            set { SetValue(IsReadOnlyTextBoxProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsReadOnlyTextBox.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsReadOnlyTextBoxProperty =
            DependencyProperty.Register("IsReadOnlyTextBox", typeof(bool), typeof(LabelWithTextBoxUserControl), new PropertyMetadata(false));

        private void AssignTextBoxStyle(bool isReadOnlyTextBox)
        {
            Style textBoxStyle = CreateTextBoxStyle(isReadOnlyTextBox);

            ContentTextBox.Style = textBoxStyle;
        }

        private Style CreateTextBoxStyle(bool isReadOnlyTextBox)
        {
            Style textBoxStyle = new Style(typeof(TextBox));
            if (isReadOnlyTextBox)
                textBoxStyle = ResourcesHelper.FindResourceAs<Style>("DeviceFieldReadonlyTextboxStyle");
            else
                textBoxStyle = ResourcesHelper.FindResourceAs<Style>("DeviceUIPropertyTextEditStyle");

            return textBoxStyle;
        }

        private void LabelWithTextBoxUserControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            AssignTextBoxStyle(IsReadOnlyTextBox);
        }

        private void LabelWithTextBoxUserControl_GotFocus(object sender, RoutedEventArgs e)
        {
            if (IsFocused)
                ContentTextBox.Focus();
        }

        public static LabelWithTextBoxUserControl Create(string dataBindingPropertyPath, string resourceTopLabel)
        {
            return Create(dataBindingPropertyPath, resourceTopLabel, false);
        }

        public static LabelWithTextBoxUserControl Create(string dataBindingPropertyPath, string resourceTopLabel, bool isReadonlyTextBox)
        {
            try
            {
                string xamlString = CreateXAMLString(dataBindingPropertyPath, isReadonlyTextBox);
                LabelWithTextBoxUserControl labelWithTextBoxUserControl = XamlHelper.CreateInstance<LabelWithTextBoxUserControl>(xamlString);
                labelWithTextBoxUserControl.TopLabelCaptionText = resourceTopLabel;
                labelWithTextBoxUserControl.IsReadOnlyTextBox = isReadonlyTextBox;
                return labelWithTextBoxUserControl;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static string CreateXAMLString(string dataBindingPropertyPath, bool isReadonlyTextBox)
        {
            string defaultAppNamespace = typeof(App).Namespace;
            string customUIPrefixNamespace = string.Format(CustomUIPrefixNamespaceFormat, typeof(LabelWithTextBoxUserControl).Namespace, defaultAppNamespace);
            string dataContextBindingString = null;
            string xamlString = null;
            if (isReadonlyTextBox)
            {
                string devicePrefixNamespace = string.Format(DevicePrefixNamespaceFormat, DeviceNamespace, defaultAppNamespace);
                dataContextBindingString = string.Format(LabelWithTextBoxBehaviorDataContextBindingFormat, dataBindingPropertyPath);
                xamlString = string.Format(LabelWithTextBoxUserControlMarkupTemplateFormat, dataContextBindingString, customUIPrefixNamespace, devicePrefixNamespace);
            }
            else
            {
                string localPrefixNamespace = string.Format(LocalPrefixNamespaceFormat, defaultAppNamespace, defaultAppNamespace);
                dataContextBindingString = string.Format(LabelWithTextBoxDataContextBindingFormat, dataBindingPropertyPath);
                xamlString = string.Format(LabelWithTextBoxUserControlMarkupTemplateFormat, dataContextBindingString, customUIPrefixNamespace, localPrefixNamespace);
            }

            return xamlString;
        }
    }
}
