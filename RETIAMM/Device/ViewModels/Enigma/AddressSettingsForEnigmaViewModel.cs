using System;
using System.Collections.Generic;
using System.Linq;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Observable;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Extensions;
using RETIAMM.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Common.Helpers;
using RETIAMM.MVVM.ModernUI.Behaviors;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class AddressSettingsForEnigmaViewModel : RETIAMMViewModelBase
    {
        public AddressSettingsForEnigmaViewModel()
            : this(null, null)
        {
        }

        public AddressSettingsForEnigmaViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            NetworkCommunicationProtocols = ObservableCollectionsHelper.UINetworkCommunicationProtocols(Contracts.Devices.NetworkCommunicationProtocols.TCP);
            SelectedNetworkCommunicationProtocol = new RETIAMMValueInfo<KVPair<NetworkCommunicationProtocols, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedNetworkCommunicationProtocol"));

            IpAddress = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("IpAddress"));

            Port = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("Port"));
        }

        public void SetupValidations(RETIAMMViewModelBase context, Func<IDeviceModel> getDeviceModel, IDeviceValue<EnigmaGprsCommunication> gprsCommunication)
        {
            this.AddValidationForSelectedNetworkCommunicationProtocol(context, getDeviceModel, SelectedNetworkCommunicationProtocol, gprsCommunication);

            this.AddValidationForEnigmaIpAddress(context, getDeviceModel, IpAddress, gprsCommunication);

            this.AddValidationForEnigmaPort(context, getDeviceModel, Port, gprsCommunication);
        }

        public void Bind(string ipAddress, string port, NetworkCommunicationProtocols? selectedNetworkCommunicationProtocol)
        {
            IpAddress.SetValue(ipAddress);
            Port.SetValue(port);
            SetSelectedNetworkCommunicationProtocol(selectedNetworkCommunicationProtocol);

            Validate();
        }

        public void SetSelectedNetworkCommunicationProtocol(NetworkCommunicationProtocols? selectedNetworkCommunicationProtocol)
        {
            SelectedNetworkCommunicationProtocol.SetValue(NetworkCommunicationProtocols.FirstOrDefault(x => x.Key == selectedNetworkCommunicationProtocol));
        }

        public RETIAMMValueInfo<KVPair<NetworkCommunicationProtocols, string>> SelectedNetworkCommunicationProtocol { get; protected set; }

        public ObservableCollectionEx<KVPair<NetworkCommunicationProtocols, string>> NetworkCommunicationProtocols { get; protected set; }

        public RETIAMMValueInfo<string> IpAddress { get; protected set; }

        public IPAddressValidator IPAddressValidator { get; protected set; }

        public RETIAMMValueInfo<string> Port { get; protected set; }

        public EnigmaGprsCommunication GetGprsCommunication()
        {
            EnigmaGprsCommunication gprsCommunication = new EnigmaGprsCommunication();
            gprsCommunication.IpAddress = IpAddress.Value;
            gprsCommunication.Port = Port.Value;
            gprsCommunication.Protocol = SelectedNetworkCommunicationProtocol.Value.With(x => x.Key, Contracts.Devices.NetworkCommunicationProtocols.TCP);
            return gprsCommunication;
        }
    }
}