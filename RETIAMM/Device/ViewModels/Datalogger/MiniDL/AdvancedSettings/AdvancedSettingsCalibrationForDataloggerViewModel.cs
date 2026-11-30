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
    public class AdvancedSettingsCalibrationForDataloggerViewModel : AdvancedSettingsSectionBaseForDataloggerViewModel
    {
        public AdvancedSettingsCalibrationForDataloggerViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause)
            : base(parent, activityCause)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            SectionHeader = ResourcesHelper.FindResourceString("Calibration");

            MiniDLCalibration = new MiniDLCalibrationViewModel(Parent);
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
        }

        public override bool Cancel()
        {
            return MiniDLCalibration.Cancel();
        }

        public MiniDLCalibrationViewModel MiniDLCalibration { get; protected set; }
    }
}
