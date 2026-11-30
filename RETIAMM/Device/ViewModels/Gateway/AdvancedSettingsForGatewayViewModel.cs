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
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.Common.IValue;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using System.Linq;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Devices;

namespace RETIAMM.Device.ViewModels.Gateway
{
    public class AdvancedSettingsForGatewayViewModel : DeviceActivityWriteBaseViewModel
    {
        public AdvancedSettingsForGatewayViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.AdvancedSettings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            SelectedDeviceStatus = new RETIAMMValueInfo<KVDeviceStatusPair>(this, "SelectedDeviceStatus");

            DeviceStatusEntries = new ObservableCollectionEx<KVDeviceStatusPair>();

            this.HeaderTitle = ResourcesHelper.FindResourceString("AdvancedConfiguration");
            this.HeaderIcon = ResourcesHelper.ImageHeaderConfiguration;
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForSelectedDeviceStatus(SelectedDeviceStatus, () => WorkOrder);         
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

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();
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
        }

        public ObservableCollectionEx<KVDeviceStatusPair> DeviceStatusEntries { get; protected set; }

        public RETIAMMValueInfo<KVDeviceStatusPair> SelectedDeviceStatus { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();
        }
    }
}