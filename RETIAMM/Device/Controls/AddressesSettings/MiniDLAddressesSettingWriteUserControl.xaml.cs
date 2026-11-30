using System;
using System.Windows.Controls;
using RETIAMM.Helpers;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Controls.AddressesSettings
{
    public partial class MiniDLAddressesSettingWriteUserControl : UserControl
    {
        public const string DeviceControlsPrefixNamespaceFormat = "xmlns:deviceControls=\"clr-namespace:{0};assembly={1}\"";
        public const string LocalPrefixNamespaceFormat = "xmlns:local=\"clr-namespace:{0};assembly={1}\"";
        public const string AddressesSettingUserControlMarkupTemplateFormat = "<deviceControls:MiniDLAddressesSettingWriteUserControl DataContext=\"{{{0}}}\" {1} {2}/>";
        public const string AddressesSettingUserControlDataContextBindingFormat = "local:ValueInfoBinding Path={0}, UpdateSourceTrigger=PropertyChanged";

        public MiniDLAddressesSettingWriteUserControl()
        {
            InitializeComponent();
        }

        public static MiniDLAddressesSettingWriteUserControl Create(string dataBindingPropertyPath)
        {
            try
            {
                string xamlString = CreateXAMLString(dataBindingPropertyPath);

                MiniDLAddressesSettingWriteUserControl addressesSettingUserControl = XamlHelper.CreateInstance<MiniDLAddressesSettingWriteUserControl>(xamlString);

                return addressesSettingUserControl;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private static string CreateXAMLString(string dataBindingPropertyPath)
        {
            string defaultAppNamespace = typeof(App).Namespace;
            string customUIPrefixNamespace = string.Format(DeviceControlsPrefixNamespaceFormat, typeof(MiniDLAddressesSettingWriteUserControl).Namespace, defaultAppNamespace);
            string localPrefixNamespace = string.Format(LocalPrefixNamespaceFormat, defaultAppNamespace, defaultAppNamespace);
            string dataContextBindingString = string.Format(AddressesSettingUserControlDataContextBindingFormat, dataBindingPropertyPath);

            string xmlString = string.Format(AddressesSettingUserControlMarkupTemplateFormat, dataContextBindingString, customUIPrefixNamespace, localPrefixNamespace);
            return xmlString;
        }

        public static bool Supports(IDeviceModel model)
        {
            return UIDeviceRules.IsMiniDLSupported(model);
        }
    }
}
