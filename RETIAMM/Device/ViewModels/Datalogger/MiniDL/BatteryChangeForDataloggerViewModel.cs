using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Events;
using RETIAMM.Common.Observable;
using RETIAMM.Common.IValue;
using RETIAMM.Extensions;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using System.Windows;
using RETIAMM.WorkOrder;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class BatteryChangeForDataloggerViewModel : DeviceActivityWriteBaseViewModel
    {
        public BatteryChangeForDataloggerViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.BatteryChange, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            ProceedVisibility = Visibility.Visible;
            HeaderTitle = ResourcesHelper.FindResourceString("ReplaceBattery");
            HeaderIcon = ResourcesHelper.ImageHeaderBatteryChange;

            AnyBatterySelected = new RETIAMMValueInfo<bool>(this, "AnyBatterySelected");
            EVCDBatterySelected = new RETIAMMValueInfo<bool>(this, "EVCDBatterySelected");
            EVCDBatterySelected.ValueChanged += new EventHandler<EventArgs>(SelectedBattery_Changed).MakeWeak(eh => EVCDBatterySelected.ValueChanged -= eh);
            ModemBatterySelected = new RETIAMMValueInfo<bool>(this, "ModemBatterySelected");
            ModemBatterySelected.ValueChanged += new EventHandler<EventArgs>(SelectedBattery_Changed).MakeWeak(eh => ModemBatterySelected.ValueChanged -= eh);

            AreBatteryTypesEnabled = new RETIAMMValueInfo<bool>(this, "AreBatteryTypesEnabled");
            AreBatteryTypesEnabled.ValidationEnabled = false;

            BatteryTypes = ObservableCollectionsHelper.UIBatteryTypes();
            SelectedBatteryType = new RETIAMMValueInfo<KVPair<BatteryTypes, string>>(this, "SelectedBatteryType");
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForAnyBatterySelected(AnyBatterySelected);

            this.AddValidationForSelectedBatteryType(SelectedBatteryType);
        }

        protected override void Bind()
        {
            base.Bind();

            AnyBatterySelected.SetValue(false);
            EVCDBatterySelected.SetValue(false);
            ModemBatterySelected.SetValue(false);
            SelectedBatteryType.SetValue(null);

            Validate();
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = null;

            if (EVCDBatterySelected.Value)
            {
                sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_ID_FIORENTINI_EXPLORER_MINI_EVCD_BATTERY_CHANGE_INITIALIZE);
            }
            else if (ModemBatterySelected.Value)
            {
                sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_ID_FIORENTINI_EXPLORER_MINI_MODEM_BATTERY_CHANGE_INITIALIZE);
            }
            else
                throw new ArgumentException("Unspecified battery");

            Activity.ClearSequence(sequence.ID, true);

            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
            values.BatteryChangeSettings.Value.Add(Batteries.M1, new BatteryInfo(EVCDBatterySelected.Value, Contracts.Devices.BatteryTypes.Single));
            values.BatteryChangeSettings.Value.Add(Batteries.M4, new BatteryInfo(ModemBatterySelected.Value, SelectedBatteryType.Value.Key));
        }

        protected override void OnDeviceContentChanged()
        {
            try
            {
                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void SelectedBattery_Changed(object sender, EventArgs e)
        {
            AnyBatterySelected.SetValue(EVCDBatterySelected.Value || ModemBatterySelected.Value);

            AreBatteryTypesEnabled.SetValue(ModemBatterySelected.Value);

            if (EVCDBatterySelected.Value)
                SelectedBatteryType.SetValue(BatteryTypes.FirstOrDefault());
        }

        public RETIAMMValueInfo<bool> EVCDBatterySelected { get; protected set; }

        public RETIAMMValueInfo<bool> ModemBatterySelected { get; protected set; }

        public RETIAMMValueInfo<bool> AnyBatterySelected { get; protected set; }

        public ObservableCollectionEx<KVPair<BatteryTypes, string>> BatteryTypes { get; protected set; }
        public RETIAMMValueInfo<KVPair<BatteryTypes, string>> SelectedBatteryType { get; protected set; }

        public RETIAMMValueInfo<bool> AreBatteryTypesEnabled { get; protected set; }     
    }
}