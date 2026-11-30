using RETIAMM.BL.Devices;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class DiscoForDroneKompactViewModel : RETIAMMViewModelBase
    {
        public DiscoForDroneKompactViewModel(DeviceActivityWriteBaseViewModel parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                Parent = parent;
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
            DiscoValuesChange = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("DiscoValuesChange"));

            LoadDemographicsData();

            MeasurePointAttribute = new RETIAMMValueInfo<KVStringPair>(this, "MeasurePointAttribute");
            MeasurePointAttribute.ValueChanged += (new EventHandler<EventArgs>(DiscoValuesChange_ValueChanged)).MakeWeak(eh => MeasurePointAttribute.ValueChanged -= eh);

            InternalShunt = new RETIAMMValueInfo<KVStringPair>(this, "InternalShunt");
            InternalShunt.ValueChanged += (new EventHandler<EventArgs>(DiscoValuesChange_ValueChanged)).MakeWeak(eh => InternalShunt.ValueChanged -= eh);

            ExternalShunt = new RETIAMMValueInfo<KVStringPair>(this, "ExternalShunt");
            ExternalShunt.ValueChanged += (new EventHandler<EventArgs>(DiscoValuesChange_ValueChanged)).MakeWeak(eh => ExternalShunt.ValueChanged -= eh);
        }

        private void LoadDemographicsData()
        {
            Func<string, string, KVStringPair> createItem = (id, text) =>
                        new KVStringPair(id, string.Format("{0} ({1})", text, id));

            var atcs = ATCDB.SearchFor(App.UserContext.IDN, Parent.Device.Model.Name);
            MeasurePointAttributes = atcs.CreateObservable(atc => createItem(atc.TATC.ToString(CultureInfo.InvariantCulture), atc.DESA), withEmptyItem: true);

            var shucars = SHUCARDB.SearchFor(App.UserContext.IDN, Parent.Device.Model.Name);

            InternalShunts = shucars.CreateObservable(shucar => createItem(shucar.IDCARSH, shucar.DESS), withEmptyItem: true);
            ExternalShunts = shucars.CreateObservable(shucar => createItem(shucar.IDCARSH, shucar.DESS), withEmptyItem: true);
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            this.AddValidationForDiscoEnigma(context);
        }

        public void Bind(IDeviceValue<EnigmaDisco> value)
        {
            base.Bind();

            OriginalValue = value;


            Func<KvpStringObservableCollection, string, KVStringPair> createItem = (collection, deviceValue) =>
            {
                KVStringPair kvp = collection.GetItemWithKey(deviceValue);
                if (kvp == null)
                    kvp = collection.Add(deviceValue);
                return kvp;
            };

            if (!OriginalValue.Value.MeasurePointAttribute.IsNullOrEmpty())
                MeasurePointAttribute.SetValue(createItem(MeasurePointAttributes, OriginalValue.Value.MeasurePointAttribute));
            else
                MeasurePointAttribute.SetValue(MeasurePointAttributes.GetEmptyItem());

            if (!OriginalValue.Value.ExternalShunt.IsNullOrEmpty())
                ExternalShunt.SetValue(createItem(ExternalShunts, OriginalValue.Value.ExternalShunt));
            else
                ExternalShunt.SetValue(ExternalShunts.GetEmptyItem());

            if (!OriginalValue.Value.InternalShunt.IsNullOrEmpty())
                InternalShunt.SetValue(createItem(InternalShunts, OriginalValue.Value.InternalShunt));
            else
                InternalShunt.SetValue(InternalShunts.GetEmptyItem());

            Validate();
        }

        private void DiscoValuesChange_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                try
                {
                    using (MaskChanges())
                        DiscoValuesChange.SetValue(!DiscoValuesChange.Value);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }

        public EnigmaDisco GetValue()
        {
            string measurePointAttribute = MeasurePointAttribute.Value.With(x => x.Key.With(y => y, "0"));
            string internalShunt = InternalShunt.Value.With(x => x.Key.With(y => y, "0"));
            string externalShunt = ExternalShunt.Value.With(x => x.Key.With(y => y, "0"));

            return new EnigmaDisco(measurePointAttribute, internalShunt, externalShunt);
        }

        public new DeviceActivityWriteBaseViewModel Parent { get; protected set; }

        public IDeviceValue<EnigmaDisco> OriginalValue { get; protected set; }

        public RETIAMMValueInfo<bool> DiscoValuesChange { get; protected set; }

        public KvpStringObservableCollection MeasurePointAttributes { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> MeasurePointAttribute { get; protected set; }

        public KvpStringObservableCollection InternalShunts { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> InternalShunt { get; protected set; }

        public KvpStringObservableCollection ExternalShunts { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> ExternalShunt { get; protected set; }
    }
}
