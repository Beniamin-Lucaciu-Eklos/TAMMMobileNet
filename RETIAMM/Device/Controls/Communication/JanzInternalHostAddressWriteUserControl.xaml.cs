using System;
using System.Collections.Generic;
using System.IO;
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
using System.Xaml;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Controls.Communication
{
    /// <summary>
    /// Interaction logic for JanzInternalHostAddressWriteUserControl.xaml
    /// </summary>
    public partial class JanzInternalHostAddressWriteUserControl : UserControl
    {
        public const string DeviceControlsPrefixNamespaceFormat = "xmlns:deviceControls=\"clr-namespace:{0};assembly={1}\"";
        public const string LocalPrefixNamespaceFormat = "xmlns:local=\"clr-namespace:{0};assembly={1}\"";
        public const string JanzInternalHostAddressWriteUserControlUserControlMarkupTemplateFormat = "<deviceControls:JanzInternalHostAddressWriteUserControl DataContext=\"{{{0}}}\" {1} {2}/>";
        public const string JanzInternalHostAddressWriteUserControlDataContextBindingFormat = "local:ValueInfoBindingExtension Path={0}, UpdateSourceTrigger=PropertyChanged";

        public JanzInternalHostAddressWriteUserControl()
        {
            InitializeComponent();
        }

        public bool IsIPAddressReadOnly
        {
            get { return (bool)GetValue(IsIPAddressReadOnlyProperty); }
            set { SetValue(IsIPAddressReadOnlyProperty, value); }
        }

        // Using a DependencyProperty as the backing store for IsIPAddressReadOnly.  This enables animation, styling, binding, etc...
        public static readonly DependencyProperty IsIPAddressReadOnlyProperty =
            DependencyProperty.Register("IsIPAddressReadOnly", typeof(bool), typeof(JanzInternalHostAddressWriteUserControl), new PropertyMetadata(false, OnIsIPAddressReadOnlyPropertyChanged));

        private static void OnIsIPAddressReadOnlyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
           var ucHostAddressWriteUserControl = d as JanzInternalHostAddressWriteUserControl;
            ucHostAddressWriteUserControl.AssignIpAddressIsReadOnly();
        }

        private void AssignIpAddressIsReadOnly()
        {
            txtIpAddress.IsReadOnly = IsIPAddressReadOnly;
        }

        public JanzInternalHostAddressWriteUserControl WithIsIPAddressReadOnly()
        {
            IsIPAddressReadOnly = true;
            return this;
        }

        public static JanzInternalHostAddressWriteUserControl Create(string dataBindingPropertyPath)
        {
            try
            {
                string xamlString = CreateXAMLString(dataBindingPropertyPath);
                JanzInternalHostAddressWriteUserControl ucHostAddress = XamlHelper.CreateInstance<JanzInternalHostAddressWriteUserControl>(xamlString);
                return ucHostAddress;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static string CreateXAMLString(string dataBindingPropertyPath)
        {
            string defaultAppNamespace = typeof(App).Namespace;
            string customUIPrefixNamespace = string.Format(DeviceControlsPrefixNamespaceFormat, typeof(JanzInternalHostAddressWriteUserControl).Namespace, defaultAppNamespace);
            string localPrefixNamespace = string.Format(LocalPrefixNamespaceFormat, defaultAppNamespace, defaultAppNamespace);
            string dataContextBindingString = string.Format(JanzInternalHostAddressWriteUserControlDataContextBindingFormat, dataBindingPropertyPath);

            string xmlString = string.Format(JanzInternalHostAddressWriteUserControlUserControlMarkupTemplateFormat, dataContextBindingString, customUIPrefixNamespace, localPrefixNamespace);
            return xmlString;
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsHostAddressSupported(model);
        }
    }
}