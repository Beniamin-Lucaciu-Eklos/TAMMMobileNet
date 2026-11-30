using RETIAMM.Common;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using DBEnum;
using RETIAMM.Extensions;
using System.Linq.Expressions;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class ClientItemViewModel : RETIAMMViewModelBase
    {
        private DeviceValueInfo<RemoteClient> _originalValue;
        
        public ClientItemViewModel()
            : this(null, null)
        {

        }

        public ClientItemViewModel(DeviceActivityWriteBaseViewModel parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                Initialize();
                Bind();
                AcceptChanges();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void Initialize()
        {
            _originalValue = new DeviceValueInfo<RemoteClient>(this, "DeviceClient");
            _originalValue.Value = new RemoteClient();

            ShowGprsView = new RETIAMMValueInfo<bool>(this, "ShowGprsView");
            ShowGsmView = new RETIAMMValueInfo<bool>(this, "ShowGsmView");
            IPAddress = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("IPAddress"));
            Port = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("Port"));
            Telephone = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("Telephone"));

            SelectedCommunicationType = new RETIAMMValueInfo<KVStringPair>(this, FormatValidationPropertyWithParentPropertyName("SelectedCommunicationType"));
            SelectedCommunicationType.ValueChanged += new EventHandler<EventArgs>(SelectedCommunicationType_ValueChanged).MakeWeak(eh => SelectedCommunicationType.ValueChanged -= eh);

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            CommunicationTypes = ObservableCollectionsHelper.UICommunicationTypes();
        }

        public void SetupValidations(RETIAMMViewModelBase context, bool isSupported)
        {
            this.AddValidationForClientItemSelectedCommunicationType(context, _originalValue, isSupported);

            this.AddValidationForClientItemIPAddress(context, _originalValue, isSupported);

            this.AddValidationForClientItemPort(context, _originalValue, isSupported);

            this.AddValidationForClientItemTelephone(context, _originalValue, isSupported);
        }

        public void Bind(RemoteClient currentValue, RemoteClient originalValue)
        {
            _originalValue.Value.GetValuesFrom(originalValue);

            SelectedCommunicationType.SetValue(CommunicationTypes.FirstOrDefault(x =>
                                                x.Key == DBEnum<CommunicationTypes>.GetDBValue(currentValue.With(y => y.Type))));

            IPAddress.SetValue(currentValue.With(x => x.IPAddress));
            Port.SetValue(currentValue.With(x => x.Port));
            Telephone.SetValue(currentValue.With(x => x.Telephone));

            Bind();

            Validate();
        }

        private void SelectedCommunicationType_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                CommunicationTypes selectedCommunicationType;
                string selectedCommunicationTypeKey = SelectedCommunicationType.Value.With(x => x.Key);
                DBEnum<CommunicationTypes>.TryParseDBValue(selectedCommunicationTypeKey, out selectedCommunicationType);
                switch (selectedCommunicationType)
                {
                    case Contracts.Devices.CommunicationTypes.GPRS:
                        ShowGprsView.SetValue(true);
                        ShowGsmView.SetValue(false);
                        break;

                    case Contracts.Devices.CommunicationTypes.GSM:
                        ShowGprsView.SetValue(false);
                        ShowGsmView.SetValue(true);
                        break;

                    default:
                        ShowGprsView.SetValue(false);
                        ShowGsmView.SetValue(false);
                        break;
                }

                IPAddress.ValidationContext.Validate(IPAddress.PropertyName, IPAddress);
                Port.ValidationContext.Validate(Port.PropertyName, Port);
                Telephone.ValidationContext.Validate(Telephone.PropertyName, Telephone);
            }
        }

        public RemoteClient GetRemoteClient()
        {
            RemoteClient client = new RemoteClient();
            client.Type = DBEnum<CommunicationTypes>.ParseDBValue(SelectedCommunicationType.Value.Key);
            client.IPAddress = IPAddress.Value;
            client.Port = Port.Value;
            client.Telephone = Telephone.Value;
            return client;
        }

        public KvpStringObservableCollection CommunicationTypes { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> SelectedCommunicationType { get; protected set; }

        public RETIAMMValueInfo<bool> ShowGprsView { get; protected set; }

        public RETIAMMValueInfo<bool> ShowGsmView { get; protected set; }

        public RETIAMMValueInfo<string> IPAddress { get; protected set; }

        public RETIAMMValueInfo<string> Port { get; protected set; }

        public RETIAMMValueInfo<string> Telephone { get; protected set; }
    }
}