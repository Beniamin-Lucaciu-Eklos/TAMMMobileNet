using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Menu;
using RETIAMM.Commands;
using RETIAMM.CustomUI;
using RETIAMM.Common;
using RETIAMM.Common.IValue;
using RETIAMM.Device.Controls.Communication;
using RETIAMM.Device.Controls.General;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class CrossCallForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        public CrossCallForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.CrossCall, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            ClientItem1 = new ClientItemViewModel(this, "ClientItem1");
            ClientItem2 = new ClientItemViewModel(this, "ClientItem2");

            HeaderTitle = ResourcesHelper.FindResourceString("CommunicationSettings");
            HeaderIcon = ResourcesHelper.ImageHeaderCommunication;
        }

        protected override void SetupValidations()
        {
            ClientItem1.SetupValidations(this, UIDeviceRules.IsClient1Supported(WorkOrder.Device.Model));
            ClientItem2.SetupValidations(this, UIDeviceRules.IsClient2Supported(WorkOrder.Device.Model));
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();

            IDevice device = WorkOrder.Device;
        }

        public ClientItemViewModel ClientItem1 { get; protected set; }
        public ClientItemViewModel ClientItem2 { get; protected set; }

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
            IDevice device = WorkOrder.Device;

            values.Client1.SetValue(ClientItem1.GetRemoteClient());
            values.Client2.SetValue(ClientItem2.GetRemoteClient());
        }

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            using (CrossCallDialogViewModel vmCrossCallDialog = new CrossCallDialogViewModel(null, null))
            {
                WindowHelper.ShowDialog<CrossCallDialog, CrossCallDialogViewModel>(vmCrossCallDialog);
            }

            e.Cancel = true;
        }

        public override void ReconciliateOrganizer()
        {
            base.ReconciliateOrganizer();

            IOrganizerRows activityDB = Activity.DB;
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();
        }
    }
}
