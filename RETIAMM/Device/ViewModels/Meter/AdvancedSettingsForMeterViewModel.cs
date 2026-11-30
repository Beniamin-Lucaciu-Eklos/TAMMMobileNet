using System;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.IValue;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using DBEnum;
using RETIAMM.Extensions;
using System.Linq;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Helpers;
using System.Globalization;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class AdvancedSettingsForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        public AdvancedSettingsForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.AdvancedSettings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            SelectedDeviceStatus = new RETIAMMValueInfo<KVDeviceStatusPair>(this, "SelectedDeviceStatus");

            DeviceStatusEntries = new ObservableCollectionEx<KVDeviceStatusPair>();

            SelectedOrphanNetworkStatusMode = new RETIAMMValueInfo<KVPair<DLMSPM1OrphanNetworkStatusMode, string>>(this, "SelectedOrphanNetworkStatusMode");
            OrphanNetworkStatusModes = ObservableCollectionsHelper.UIOrphanNetworkStatusModes();

            CO2CTR = new RETIAMMValueInfo<string>(this, "CO2CTR");
            H2CTR = new RETIAMMValueInfo<string>(this, "H2CTR");
            PCSCTR = new RETIAMMValueInfo<string>(this, "PCSCTR");
            DGasCTR = new RETIAMMValueInfo<string>(this, "DGasCTR");

            this.HeaderTitle = ResourcesHelper.FindResourceString("AdvancedConfiguration");
            this.HeaderIcon = ResourcesHelper.ImageHeaderConfiguration;
        }

        protected override void SetupValidations()
        {
            this.AddValidationForSelectedDeviceStatus(SelectedDeviceStatus, () => WorkOrder);

            this.AddValidationForSelectedOrphanNetworkStatusMode(SelectedOrphanNetworkStatusMode, () => WorkOrder);

            this.AddValidationForCO2CTR(CO2CTR, () => WorkOrder);

            this.AddValidationForH2CTR(H2CTR, () => WorkOrder);

            this.AddValidationForPCSCTR(PCSCTR, () => WorkOrder);

            this.AddValidationForDGasCTR(DGasCTR, () => WorkOrder);
            
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            IDevice device = WorkOrder.Device;
            IDeviceModel model = device.Model;

            DeviceStatusEntries.Clear();
            if (device.Status.IsValid)
            {
                if (device.Status.Value != DeviceStatus.InError)
                {
                    bool canBeNotConfigured = model.Supports(ModelParam.UNITS_STATUS_NOT_CONFIGURED);
                    bool canBeMaintenance = model.Supports(ModelParam.UNITS_STATUS_MAINTENANCE);
                    bool canBeNormal = model.Supports(ModelParam.UNITS_STATUS_NORMAL);

                    if (canBeNotConfigured && device.Status.Value == DeviceStatus.NotConfigured)
                    {
                        canBeMaintenance = model.Supports(ModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_MAINTENANCE);
                        canBeNormal = model.Supports(ModelParam.UNITS_STATUS_FROM_NOT_CONFIGURED_TO_NORMAL);
                    }

                    if (canBeMaintenance && device.Status.Value == DeviceStatus.Maintenance)
                    {
                        canBeNotConfigured = model.Supports(ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NOT_CONFIGURED);
                        canBeNormal = model.Supports(ModelParam.UNITS_STATUS_FROM_MAINTENANCE_TO_NORMAL);
                    }

                    if (canBeNormal && device.Status.Value == DeviceStatus.Normal)
                    {
                        canBeNotConfigured = model.Supports(ModelParam.UNITS_STATUS_FROM_NORMAL_TO_NOT_CONFIGURED);
                        canBeMaintenance = model.Supports(ModelParam.UNITS_STATUS_FROM_NORMAL_TO_MAINTENANCE);
                    }

                    if (canBeNotConfigured)
                        DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.NotConfigured, ContractsResources.GetLocalizedDBDescription(DeviceStatus.NotConfigured)));

                    if (canBeMaintenance)
                        DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.Maintenance, ContractsResources.GetLocalizedDBDescription(DeviceStatus.Maintenance)));

                    if (canBeNormal)
                        DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.Normal, ContractsResources.GetLocalizedDBDescription(DeviceStatus.Normal)));

                    SelectedDeviceStatus.SetValue(DeviceStatusEntries.FirstOrDefault(x => x.Key == WorkOrder.Device.Status.Value));
                }
                else
                {
                    DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.InError, ContractsResources.GetLocalizedDBDescription(DeviceStatus.InError)));
                    SelectedDeviceStatus.SetValue(DeviceStatusEntries.First(x => x.Key == DeviceStatus.InError));
                }
            }

            if (device.PM1NetworkStatus.IsValid)
            {
                var selectedOrphanNetworkStatusMode = device.PM1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano)
                    ? DLMSPM1OrphanNetworkStatusMode.Active : DLMSPM1OrphanNetworkStatusMode.Inactive;
                SelectedOrphanNetworkStatusMode.SetValue(OrphanNetworkStatusModes.FirstOrDefault(x => x.Key == selectedOrphanNetworkStatusMode));
            }
            else
                SelectedOrphanNetworkStatusMode.SetValue(null);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;
            CO2CTR.SetValue(Device.CO2CTR.IsValid ? Device.CO2CTR.Value.ToString() : null);
            H2CTR.SetValue(Device.H2CTR.IsValid ? Device.H2CTR.Value.ToString() : null);
            PCSCTR.SetValue(Device.PCSCTR.IsValid ? Device.PCSCTR.Value.ToString() : null);
            DGasCTR.SetValue(Device.DGasCTR.IsValid ? Device.DGasCTR.Value.ToString() : null);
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

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            values.Status.SetValue(SelectedDeviceStatus.Value.Key);

            if (UIDeviceRules.IsPM1OrfanoSupported(Device.Model))
            {
                UniTSPM1NetworkStatusModeFlags orphanFlags = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.Orfano, SelectedOrphanNetworkStatusMode.Value.With(x => x.Key) == DLMSPM1OrphanNetworkStatusMode.Active);
                values.PM1NetworkStatus.SetValue(orphanFlags);
            }
            else
                values.PM1NetworkStatus.Invalidate();

            if (UIDeviceRules.IsCO2CTRSupported(WorkOrder.Device.Model))
                values.CO2CTR.SetValue(CO2CTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsH2CTRSupported(WorkOrder.Device.Model))
                values.H2CTR.SetValue(H2CTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsPCSCTRSupported(WorkOrder.Device.Model))
                values.PCSCTR.SetValue(PCSCTR.Value.TryParseAsFloat() ?? 0);
            if (UIDeviceRules.IsDGasCTRSupported(WorkOrder.Device.Model))
                values.DGasCTR.SetValue(DGasCTR.Value.TryParseAsFloat() ?? 0);
        }

        public ObservableCollectionEx<KVDeviceStatusPair> DeviceStatusEntries { get; protected set; }

        public RETIAMMValueInfo<KVDeviceStatusPair> SelectedDeviceStatus { get; protected set; }

        public ObservableCollectionEx<KVPair<DLMSPM1OrphanNetworkStatusMode, string>> OrphanNetworkStatusModes { get; protected set; }

        public RETIAMMValueInfo<KVPair<DLMSPM1OrphanNetworkStatusMode, string>> SelectedOrphanNetworkStatusMode { get; protected set; }

        public RETIAMMValueInfo<string> CO2CTR { get; protected set; }

        public RETIAMMValueInfo<string> H2CTR { get; protected set; }

        public RETIAMMValueInfo<string> PCSCTR { get; protected set; }

        public RETIAMMValueInfo<string> DGasCTR { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();
        }
    }
}