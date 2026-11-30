using System;
using System.Collections.Generic;
using System.Linq;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Observable;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Extensions;
using RETIAMM.Extensions;
using System.Net;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLAddressesSettingViewModel : RETIAMMViewModelBase
    {
        private MiniDLAddressTypes _originalDeviceAddressType;
        private string _originalDeviceAddress;
        private string _originalDevicePort;

        private MiniDLAddressTypes _lastAddressType;
        private string _lastAddress;
        private string _lastPort;
        private string _lastSMS;

        public MiniDLAddressesSettingViewModel()
            : this(null, null, 0, null)
        {
        }

        public MiniDLAddressesSettingViewModel(RETIAMMViewModelBase parent, string propertyName, ushort addressType, string address)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            AddressTypes = ObservableCollectionsHelper.UIMiniDLAddressTypes();
            SelectedAddressType = new RETIAMMValueInfo<KVPair<MiniDLAddressTypes, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedAddressType"));
            SelectedAddressType.ValueChanged += (new EventHandler<EventArgs>(SelectedAddressType_ValueChanged)).MakeWeak(eh => SelectedAddressType.ValueChanged -= eh);

            Address = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("Address"));
            AddressDescription = new RETIAMMValueInfo<string>(this, "AddressDescription");

            Port = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("Port"));
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            this.AddValidationForMiniDLAddressesSettingSelectedAddressType(context, SelectedAddressType, () => _originalDeviceAddressType);

            this.AddValidationForMiniDLAddressesSettingAddress(context, Address, Port, () => IsAddressVisible, () => _originalDeviceAddress);

            this.AddValidationForMiniDLAddressesSettingPort(context, Port, () => IsPortVisible, () => _originalDevicePort);
        }

        public void Bind(MiniDLAddressTypes addressType, string address)
        {
            using (MaskChanges())
            {
                _originalDeviceAddressType = addressType;
                _lastAddressType = addressType;
                SelectedAddressType.SetValue(AddressTypes.FirstOrDefault(x => x.Key == _originalDeviceAddressType));

                int colonPosition = address.With(x => x.IndexOf(":"));

                if (colonPosition > 0)
                {
                    _originalDeviceAddress = address.Substring(0, colonPosition);
                    _originalDevicePort = address.Substring(colonPosition + 1, address.Length - (colonPosition + 1));
                }
                else
                {
                    _originalDeviceAddress = address;
                }

                Address.SetValue(_originalDeviceAddress);
                Port.SetValue(_originalDevicePort);
            }

            ApplyAddressType();

            Validate();
        }

        private void SelectedAddressType_ValueChanged(object sender, EventArgs e)
        {
            if (MaskedChanges)
                return;

            try
            {
                ApplyAddressType();
                _lastAddressType = GetAddressTypeOrDefault();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ApplyAddressType()
        {
            MiniDLAddressTypes selectedAddressType = GetAddressTypeOrDefault();

            IsAddressVisible = selectedAddressType != MiniDLAddressTypes.Disable;
            IsPortVisible = selectedAddressType == MiniDLAddressTypes.TCP;

            StoreLastValues();
            RestoreLastValuesFor(selectedAddressType);
            SetAddressDescription();
        }

        public RETIAMMValueInfo<KVPair<MiniDLAddressTypes, string>> SelectedAddressType { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLAddressTypes, string>> AddressTypes { get; protected set; }

        public RETIAMMValueInfo<string> Address { get; protected set; }
        public RETIAMMValueInfo<string> Port { get; protected set; }

        public RETIAMMValueInfo<string> AddressDescription { get; set; }

        private bool _IsPortVisible;
        public bool IsPortVisible { get { return _IsPortVisible; } set { _IsPortVisible = value; OnPropertyChanged(() => IsPortVisible); } }

        private bool _IsAddressVisible;
        public bool IsAddressVisible { get { return _IsAddressVisible; } set { _IsAddressVisible = value; OnPropertyChanged(() => IsAddressVisible); } }

        public MiniDLAddressTypes GetAddressTypeOrDefault()
        {
            MiniDLAddressTypes addressType = SelectedAddressType.Value != null ? SelectedAddressType.Value.Key : MiniDLAddressTypes.Disable;
            return addressType;
        }

        public string GetAddressOrDefault()
        {
            string address;

            MiniDLAddressTypes addressType = GetAddressTypeOrDefault();
            switch (addressType)
            {
                case MiniDLAddressTypes.TCP:
                    address = Address.Value + ":" + Port.Value;
                    break;

                case MiniDLAddressTypes.SMS:
                    address = Address.Value;
                    break;

                default:
                    address = string.Empty;
                    break;
            }

            return address;
        }

        private void SetAddressDescription()
        {
            MiniDLAddressTypes addressType = GetAddressTypeOrDefault();
            AddressDescription.SetValue(addressType == MiniDLAddressTypes.SMS ? ResourcesHelper.FindResourceString("SmsNumber") : ResourcesHelper.FindResourceString("Address"));
        }

        private void StoreLastValues()
        {
            if (_lastAddressType == MiniDLAddressTypes.TCP)
            {
                _lastAddress = Address.Value;
                _lastPort = Port.Value;
            }
            else if (_lastAddressType == MiniDLAddressTypes.SMS)
            {
                _lastSMS = Address.Value;
            }
        }

        private void RestoreLastValuesFor(MiniDLAddressTypes addressType)
        {
            if (addressType == MiniDLAddressTypes.TCP)
            {
                Address.SetValue(_lastAddress);
                Port.SetValue(_lastPort);
            }
            else if (addressType == MiniDLAddressTypes.SMS)
            {
                Address.SetValue(_lastSMS);
                Port.SetValue(null);
            }
            else
            {
                Address.SetValue(null);
                Port.SetValue(null);
            }
        }
    }
}