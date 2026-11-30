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

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class AdvancedSettingsForDroneKompactViewModel : DeviceActivityWriteBaseViewModel
    {
        public AdvancedSettingsForDroneKompactViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.AdvancedSettings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            SelectedDeviceStatus = new RETIAMMValueInfo<KVDeviceStatusPair>(this, "SelectedDeviceStatus");
            DeviceStatusEntries = new ObservableCollectionEx<KVDeviceStatusPair>();
            ChannelsConfigurationViewModel = new ChannelsConfigurationForDroneKompactViewModel(this, "ChannelsConfigurationViewModel");

            this.HeaderTitle = ResourcesHelper.FindResourceString("AdvancedConfiguration");
            this.HeaderIcon = ResourcesHelper.ImageHeaderConfiguration;
        }

        protected override void SetupValidations()
        {
            this.AddValidationForSelectedDeviceStatus(SelectedDeviceStatus, () => WorkOrder);
            ChannelsConfigurationViewModel.SetupValidations(this, UIDeviceRules.IsDroneKompactSupported(WorkOrder.Device.Model));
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
                DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.NotConfigured, ContractsResources.GetLocalizedDBDescription(DeviceStatus.NotConfigured)));
                DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.Maintenance, ContractsResources.GetLocalizedDBDescription(DeviceStatus.Maintenance)));
                DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.Normal, ContractsResources.GetLocalizedDBDescription(DeviceStatus.Normal)));

                if (device.Status.Value == DeviceStatus.InError)
                {
                    DeviceStatusEntries.Add(new KVDeviceStatusPair(DeviceStatus.InError, ContractsResources.GetLocalizedDBDescription(DeviceStatus.InError)));
                }
            }


            SelectedDeviceStatus.SetValue(DeviceStatusEntries.FirstOrDefault(x => x.Key == WorkOrder.Device.Status.Value));

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IEnigmaDeviceValues enigmaValues = WorkOrder.Device.Enigma;
            ChannelsConfigurationViewModel.Bind(enigmaValues);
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
            IEnigmaDeviceValues enigmaValues = values.Enigma;

            values.Status.SetValue(SelectedDeviceStatus.Value.Key);
            ChannelsConfigurationViewModel.OnSetupActivityForWriting(enigmaValues);
        }

        public ObservableCollectionEx<KVDeviceStatusPair> DeviceStatusEntries { get; protected set; }

        public RETIAMMValueInfo<KVDeviceStatusPair> SelectedDeviceStatus { get; protected set; }

        public ChannelsConfigurationForDroneKompactViewModel ChannelsConfigurationViewModel { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();
        }
    }
}