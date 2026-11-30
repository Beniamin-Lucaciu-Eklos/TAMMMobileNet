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
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Controls.Communication.Sim
{
    /// <summary>
    /// Interaction logic for PinWriteUserControl.xaml
    /// </summary>
    public partial class SimPinWriteUserControl : UserControl
    {
        public const string DeviceControlsPrefixNamespaceFormat = "xmlns:deviceControls=\"clr-namespace:{0};assembly={1}\"";
        public const string LocalPrefixNamespaceFormat = "xmlns:local=\"clr-namespace:{0};assembly={1}\"";
        public const string SimPinWriteUserControlUserControlMarkupTemplateFormat = "<deviceControls:SimPinWriteUserControl DataContext=\"{{{0}}}\" {1} {2}/>";
        public const string SimPinWriteUserControlDataContextBindingFormat = "local:ValueInfoBindingExtension Path={0}";

        public SimPinWriteUserControl()
        {
            InitializeComponent();
        }
                
        public static SimPinWriteUserControl Create(string dataBindingPropertyPath)
        {
            try
            {
                string xamlString = CreateXAMLString(dataBindingPropertyPath);
                SimPinWriteUserControl ucPin = XamlHelper.CreateInstance<SimPinWriteUserControl>(xamlString);
                return ucPin;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static string CreateXAMLString(string dataBindingPropertyPath)
        {
            string defaultAppNamespace = typeof(App).Namespace;
            string customUIPrefixNamespace = string.Format(DeviceControlsPrefixNamespaceFormat, typeof(SimPinWriteUserControl).Namespace, defaultAppNamespace);
            string localPrefixNamespace = string.Format(LocalPrefixNamespaceFormat, defaultAppNamespace, defaultAppNamespace);
            string dataContextBindingString = string.Format(SimPinWriteUserControlDataContextBindingFormat, dataBindingPropertyPath);

            string xmlString = string.Format(SimPinWriteUserControlUserControlMarkupTemplateFormat, dataContextBindingString, customUIPrefixNamespace, localPrefixNamespace);
            return xmlString;
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsPinSupported(model);
        }
    }
}
