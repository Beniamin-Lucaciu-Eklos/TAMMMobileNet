using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings
{
    public class AdvancedSettingsAnalysisDataForDataloggerViewModel : AdvancedSettingsSectionBaseForDataloggerViewModel
    {
        public AdvancedSettingsAnalysisDataForDataloggerViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause)
            : base(parent, activityCause)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            SectionHeader = ResourcesHelper.FindResourceString("AnalysisData");

            AnalysisData = new MiniDLAnalysisDataViewModel(this, "AnalysisData");
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            if (UIDeviceRules.IsMiniEVCDSupported(WorkOrder.Device.Model))
                AnalysisData.SetupValidations(this);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            if (UIDeviceRules.IsMiniEVCDSupported(WorkOrder.Device.Model))
                AnalysisData.Bind(Device.MiniDL.AnalysisData);

            Validate();
        }

        public MiniDLAnalysisDataViewModel AnalysisData { get; protected set; }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_ID_MINIDL_ADVANCED_SETTINGS_ANALYSIS_DATA);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            if (UIDeviceRules.IsMiniEVCDSupported(WorkOrder.Device.Model))
                AnalysisData.OnSetupActivityForWriting(values);
        }
    }
}