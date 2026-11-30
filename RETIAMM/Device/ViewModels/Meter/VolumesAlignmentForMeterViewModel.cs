using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.WorkOrder.Activities;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class VolumesAlignmentForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        public VolumesAlignmentForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.VolumesAlignment, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            VM = new DeviceValueInfo<double>(this, "VM", vi => new DeviceDefaultBehavior(vi));
            VB = new DeviceValueInfo<double>(this, "VB", vi => new DeviceDefaultBehavior(vi));
            VME = new DeviceValueInfo<double>(this, "VME", vi => new DeviceDefaultBehavior(vi));

            HeaderTitle = ResourcesHelper.FindResourceString("VolumeSettings");
        }

        protected override void Bind()
        {
            base.Bind();

            Bind(WorkOrder, Activity);
        }

        public void Bind(BLWorkOrder workOrder, IDeviceActivity activity)
        {
            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            IDevice device = workOrder.Device;

            VM.GetValuesFrom(device.VM, true);
            VM.Behavior.Description = device.VM.IsValid ? device.VM.Value.FormatAsUIVolume() : null;

            VB.GetValuesFrom(device.VB, true);
            VB.Behavior.Description = device.VB.IsValid ? device.VB.Value.FormatAsUIVolume() : null;

            VME.GetValuesFrom(device.VME, true);
            VME.Behavior.Description = device.VME.IsValid ? device.VME.Value.FormatAsUIVolume() : null;

            Validate();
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

        protected override void SetupValidations()
        {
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
            IDevice device = WorkOrder.Device;

            if (UIDeviceRules.IsVMSetSupported(WorkOrder.Device.Model))
                values.VM.Value = VM.Value;
            if (UIDeviceRules.IsVBSetSupported(WorkOrder.Device.Model))
                values.VB.Value = VB.Value;
            values.VME.Value = VME.Value;
        }

        public DeviceValueInfo<double> VM { get; protected set; }
        public DeviceValueInfo<double> VB { get; protected set; }
        public DeviceValueInfo<double> VME { get; protected set; }
    }
}
