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
    /// Interaction logic for HostAddressWriteUserControl.xaml
    /// </summary>
    public partial class HostAddressWriteUserControl : UserControl
    {
        public const string DeviceControlsPrefixNamespaceFormat = "xmlns:deviceControls=\"clr-namespace:{0};assembly={1}\"";
        public const string LocalPrefixNamespaceFormat = "xmlns:local=\"clr-namespace:{0};assembly={1}\"";
        public const string HostAddressWriteUserControlUserControlMarkupTemplateFormat = "<deviceControls:HostAddressWriteUserControl DataContext=\"{{{0}}}\" {1} {2}/>";
        public const string HostAddressWriteUserControlDataContextBindingFormat = "local:ValueInfoBindingExtension Path={0}, UpdateSourceTrigger=PropertyChanged";

        public HostAddressWriteUserControl()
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
            DependencyProperty.Register("IsIPAddressReadOnly", typeof(bool), typeof(HostAddressWriteUserControl), new PropertyMetadata(false, OnIsIPAddressReadOnlyPropertyChanged));

        private static void OnIsIPAddressReadOnlyPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
           var ucHostAddressWriteUserControl = d as HostAddressWriteUserControl;
            ucHostAddressWriteUserControl.AssignIpAddressIsReadOnly();
        }

        private void AssignIpAddressIsReadOnly()
        {
            txtIpAddress.IsReadOnly = IsIPAddressReadOnly;
        }

        public HostAddressWriteUserControl WithIsIPAddressReadOnly()
        {
            IsIPAddressReadOnly = true;
            return this;
        }

        public static HostAddressWriteUserControl Create(string dataBindingPropertyPath)
        {
            try
            {
                string xamlString = CreateXAMLString(dataBindingPropertyPath);
                HostAddressWriteUserControl ucHostAddress = XamlHelper.CreateInstance<HostAddressWriteUserControl>(xamlString);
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
            string customUIPrefixNamespace = string.Format(DeviceControlsPrefixNamespaceFormat, typeof(HostAddressWriteUserControl).Namespace, defaultAppNamespace);
            string localPrefixNamespace = string.Format(LocalPrefixNamespaceFormat, defaultAppNamespace, defaultAppNamespace);
            string dataContextBindingString = string.Format(HostAddressWriteUserControlDataContextBindingFormat, dataBindingPropertyPath);

            string xmlString = string.Format(HostAddressWriteUserControlUserControlMarkupTemplateFormat, dataContextBindingString, customUIPrefixNamespace, localPrefixNamespace);
            return xmlString;
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsHostAddressSupported(model);
        }
    }
}