using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.WorkOrder;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniEVCDVolumesAlignmentViewModel : DeviceActivityWriteBaseViewModel
    {
        public MiniEVCDVolumesAlignmentViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.VolumesAlignment, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            VM = new RETIAMMValueInfo<int?>(this, "VM");
            ClearVBNeeded = new RETIAMMValueInfo<bool>(this, "ClearVBNeeded");
            ClearVERRAndVBENeeded = new RETIAMMValueInfo<bool>(this, "ClearVERRAndVBENeeded");

            HeaderTitle = ResourcesHelper.FindResourceString("VolumeSettings");
            AcceptChanges();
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

            VM.GetValuesFrom(device.MiniDL.FlowComputer.VolumesVMSet);

            ClearVBNeeded.SetValue(false);
            ClearVERRAndVBENeeded.SetValue(false);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            if (RETIAMMDebug.DEBUG_COMM_DEMO)
            {
                VM.SetValue(Device.MiniDL.FlowComputer.VolumesVMSet.Value);
                ClearVBNeeded.SetValue(Device.MiniDL.FlowComputer.VolumesClearVBNeeded.Value);
                ClearVERRAndVBENeeded.SetValue(Device.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.Value);
            }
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
            base.SetupValidations();

            this.AddValidationForVM(VM, () => WorkOrder);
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

            values.MiniDL.FlowComputer.VolumesVMSet.Value = VM.Value ?? 0;
            values.MiniDL.FlowComputer.VolumesClearVBNeeded.SetValue(ClearVBNeeded.Value);
            values.MiniDL.FlowComputer.VolumesClearVERRAndVBENeeded.SetValue(ClearVERRAndVBENeeded.Value);
        }

        public RETIAMMValueInfo<int?> VM { get; protected set; }

        public RETIAMMValueInfo<bool> ClearVBNeeded { get; protected set; }

        public RETIAMMValueInfo<bool> ClearVERRAndVBENeeded { get; protected set; }
    }
}