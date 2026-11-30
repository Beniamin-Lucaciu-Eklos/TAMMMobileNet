using RETIAMM.Commands;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System;
using System.Linq;
using System.Windows;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Wizard;
using System.Collections.Generic;
using RETIAMM.Device.Controls.Batteries;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Events;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForDLMSUniTSViewModel : BatteryChangeForMeterViewModelBase, IPendingCapable
    {
        public BatteryChangeForDLMSUniTSViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            BatteryChangeDLMSUniTSWizard = new BatteryChangeDlmsUniTSWizardViewModel(this, "BatteryChangeDLMSUniTSWizard", this);
        }

        public override void OnSetupActivityForWriting()
        {

        }

        public override bool Cancel()
        {
            return BatteryChangeDLMSUniTSWizard.Cancel();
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

        public BatteryChangeDlmsUniTSWizardViewModel BatteryChangeDLMSUniTSWizard { get; protected set; }
    }

    public class BatteryChangeDlmsUniTSWizardViewModel : WizardViewModel<IDeviceActivityPerformer>
    {
        public BatteryChangeDlmsUniTSWizardViewModel(BatteryChangeForDLMSUniTSViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer)
        {
            Parent = parent;
            ProvideSteps(CreateBatteryChangeSteps());
        }

        public new BatteryChangeForDLMSUniTSViewModel Parent { get; protected set; }

        protected override void MoveToPreviousStep()
        {
            ClearStepsStatus();
            base.MoveToPreviousStep();
        }

        private List<WizardStep<IDeviceActivityPerformer>> CreateBatteryChangeSteps()
        {
            var vmStep1 = new BatteryChangeDLMSUniTSStep1ViewModel(this, PropertyName, ExecutionController);
            vmStep1.Completed += wizardStep => MoveToNextStep();

            var vmStep2 = new BatteryChangeDLMSUniTSStep2ViewModel(this, PropertyName, ExecutionController);

            return new List<WizardStep<IDeviceActivityPerformer>>()
            {
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep1, ViewType = typeof(BatteryChangeDLMSUniTSStep1WriteUserControl) },
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep2, ViewType = typeof(BatteryChangeDLMSUniTSStep2WriteUserControl) },
            };
        }

        public Batteries? WorkingBattery { get; set; }
    }

    public abstract class BatteryChangeDLMSUniTSStepViewModelBase : WizardDeviceActivityStepViewModel
    {
        public BatteryChangeDLMSUniTSStepViewModelBase(BatteryChangeDlmsUniTSWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer, string displayName, SequenceModelParam sequenceID)
            : base(parent, propertyName, performer, displayName)
        {
            Parent = parent;
            SequenceID = sequenceID;
            CreateCommands();
        }

        public new BatteryChangeDlmsUniTSWizardViewModel Parent { get; protected set; }

        protected SequenceModelParam SequenceID { get; private set; }

        protected void PerformProceed()
        {
            IsCompleted = IsValidStep = false;
            try
            {
                ProceedResult result = Proceed(this);
                IsValidStep = IsCompleted = result.Executed && result.AreAllCriticalOperationsSuccessfulOrUnapplicable;
                if (IsCompleted)
                    OnCompleted();
            }
            catch (Exception ex)
            {
                IsCompleted = IsValidStep = false;
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }

    public class BatteryChangeDLMSUniTSStep1ViewModel : BatteryChangeDLMSUniTSStepViewModelBase
    {
        public BatteryChangeDLMSUniTSStep1ViewModel(BatteryChangeDlmsUniTSWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
            : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeDLMSUniTSStep1DisplayName"),
                    SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH)
        {
            Initialize();
        }

        protected void Initialize()
        {
            var firstAndSecondBatteries = new List<Contracts.Devices.Batteries>();
            if (UIDeviceRules.IsBattery0Supported(Activity.Device.Model))
                firstAndSecondBatteries.Add(Contracts.Devices.Batteries.First);
            if (UIDeviceRules.IsBattery1Supported(Activity.Device.Model))
                firstAndSecondBatteries.Add(Contracts.Devices.Batteries.Second);

            Batteries = ObservableCollectionsHelper.UIBatteries(firstAndSecondBatteries);

            SelectedBattery = new ValueInfo<KVPair<Batteries, string>>(this, "SelectedBattery");
            SelectedBattery.ValueChanged += new EventHandler<EventArgs>(SelectedBattery_ValueChanged).MakeWeak(eh => SelectedBattery.ValueChanged -= eh); ;

            BatteryCapacity = new ValueInfo<int?>(this, "BatteryCapacity");

            TotOperationDurationMinutes = new ValueInfo<ushort?>(this, "TotOperationDurationMinutes");
            TotOperationDurationMinutesValidator = new IntRangeValidator { MinValue = 1, MaxValue = int.MaxValue };

            SetupValidations();
            Validate();
        }

        protected void SetupValidations()
        {
            this.AddValidationForSelectedBattery(SelectedBattery);

            CapacityValidator = new IntRangeValidator { MinValue = 1, MaxValue = int.MaxValue };

            this.AddValidationForBatteryCapacity(BatteryCapacity);

            this.AddValidationForTotOperationDurationMinutes(TotOperationDurationMinutes);
        }

        public override void BeforeShow()
        {
            base.BeforeShow();

            if (UIDeviceRules.IsPendingActivityCountdownSupported(Activity.Device.Model))
            {
                Mediator.Instance.NotifyColleagues(App.MessagePendingActivityStopCountdown, false);
            }
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceID);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            BatteryChangeSettings settings = new BatteryChangeSettings();
            settings.Add(SelectedBattery.Value.Key, new BatteryInfo(BatteryCapacity.Value, true));
            settings.OperationDurationTotalMinutes = TotOperationDurationMinutes.Value.Value;

            values.BatteryChangeSettings.SetValue(settings);
        }

        public override void ReconciliateSequenceResult(SequenceModelParam sequenceID)
        {
            //don't reconciliate in this step
        }

        public override void OnExecutionResult(IDeviceActivityPerformEventArgs e)
        {
            try
            {
                if (UIDeviceRules.IsPendingActivityCountdownSupported(e.Activity.Device.Model))
                {
                    if (e.Activity.CurrentSequence.AreAllCriticalOperationsSuccessfulOrUnapplicable)
                    {
                        PendingActivityProgressParams progressParams = new PendingActivityProgressParams
                        (
                            ClientResources.GetResourceString("PendingActivityinProgressBatteryChange"),
                            TimeSpan.FromMinutes(TotOperationDurationMinutes.Value.Value),
                            isActivityEndingCommandAllowed: UIDeviceRules.IsPendingActivityCountdownEndingCapabilitySupported(e.Activity.Device.Model),
                            vmActivity: Parent.Parent
                        );

                        Mediator.Instance.NotifyColleagues(App.MessagePendingActivityStartCountdown, progressParams);
                    }
                    else
                        Mediator.Instance.NotifyColleagues(App.MessagePendingActivityStopCountdown, false);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void SelectedBattery_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                Parent.WorkingBattery = SelectedBattery.Value != null ? SelectedBattery.Value.Key : (Contracts.Devices.Batteries?)null;

                int? batteryCapacity = null;
                if (SelectedBattery.Value != null && SelectedBattery.Value.Key == Contracts.Devices.Batteries.First)
                    batteryCapacity = WorkOrder.Device.Battery0.Value.With(x => x.InitialCapacity);
                else if (SelectedBattery.Value != null && SelectedBattery.Value.Key == Contracts.Devices.Batteries.Second)
                    batteryCapacity = WorkOrder.Device.Battery1.Value.With(x => x.InitialCapacity);
                BatteryCapacity.SetValue(batteryCapacity);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
            }
        }

        public ObservableCollectionEx<KVPair<Batteries, string>> Batteries { get; protected set; }

        public ValueInfo<KVPair<Batteries, string>> SelectedBattery { get; protected set; }

        public ValueInfo<int?> BatteryCapacity { get; protected set; }

        public IntRangeValidator CapacityValidator { get; protected set; }

        public ValueInfo<ushort?> TotOperationDurationMinutes { get; protected set; }

        public IntRangeValidator TotOperationDurationMinutesValidator { get; protected set; }

        public RelayCommand BatteryChangeStartCommand { get; protected set; }

        protected override void CreateCommands()
        {
            BatteryChangeStartCommand = new RelayCommand(() => PerformProceed());
        }
    }

    public class BatteryChangeDLMSUniTSStep2ViewModel : BatteryChangeDLMSUniTSStepViewModelBase
    {
        public BatteryChangeDLMSUniTSStep2ViewModel(BatteryChangeDlmsUniTSWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
            : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeDLMSUniTSStep2DisplayName"),
                    SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_INITIALIZE_AND_REVOKE_AUTH)
        {
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceID);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;

            BatteryChangeSettings settings = new BatteryChangeSettings();
            BatteryInfo bi = new BatteryInfo(null, null, false, BatteryTypes.Single, true);
            settings.Add(Parent.WorkingBattery.Value, bi);
            values.BatteryChangeSettings.SetValue(settings);
        }

        [MediatorMessageSink(App.MessagePendingActivityEnd)]
        public void OnEndActivityRequest(bool dummy)
        {
            Application.Current.Dispatcher.Invoke(new Action(() =>
            {
                try
                {
                    if (UIDeviceRules.IsPendingActivityCountdownEndingCapabilitySupported(Activity.Device.Model))
                        PerformProceed();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }));
        }

        public RelayCommand BatteryChangeInitializeCommand { get; protected set; }

        protected override void CreateCommands()
        {
            BatteryChangeInitializeCommand = new RelayCommand(() => PerformProceed());
        }
    }
}