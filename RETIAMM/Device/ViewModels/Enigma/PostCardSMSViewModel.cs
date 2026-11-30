using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.WorkOrder;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class PostCardSMSViewModel : DeviceActivityWriteBaseViewModel
    {
        public PostCardSMSViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.PostcardSMS, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            PostCardReasonValues = ObservableCollectionsHelper.UIPostCardReasonValues();
            SelectedPostCardReasonValue = new RETIAMMValueInfo<KVPair<EnigmaPostCardReasonValues, string>>(this, FormatValidationPropertyWithParentPropertyName("SelectedPostCardReasonValue"));
        }

        protected override void SetupValidations()
        {
            this.AddValidationForSelectedPostCardReasonValue(SelectedPostCardReasonValue, () => WorkOrder);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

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

            enigmaValues.PostCardReasonValue.SetValue(SelectedPostCardReasonValue.Value.Key);
        }

        public override ProceedResult Proceed(IDeviceActivityPerformer performer)
        {
            try
            {
                ProceedResult result = base.Proceed(performer);

                if (result.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                    RaiseCloseRequest(MVVM.Views.CloseViewResult.OK);

                return result;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
                return new ProceedResult();
            }
        }


        public RETIAMMValueInfo<KVPair<EnigmaPostCardReasonValues, string>> SelectedPostCardReasonValue { get; protected set; }

        public ObservableCollectionEx<KVPair<EnigmaPostCardReasonValues, string>> PostCardReasonValues { get; protected set; }
    }
}