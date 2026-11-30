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
    public class BatteryChangeForItronGallusViewModel : BatteryChangeForMeterViewModelBase, IPendingCapable
    {
        public BatteryChangeForItronGallusViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            BatteryChangeItronGallusWizard = new BatteryChangeItronGallusWizardViewModel(this, "BatteryChangeItronGallusWizard", this);
        }

        public override void OnSetupActivityForWriting()
        {
        }

        public override bool Cancel()
        {
            return BatteryChangeItronGallusWizard.Cancel();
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

        private bool CanShowProceed()
        {
            return WorkOrder.Device.Model.Name == DeviceModelNames.ITRON_GALLUS_CELL;
        }

        public BatteryChangeItronGallusWizardViewModel BatteryChangeItronGallusWizard { get; protected set; }
    }

    public class BatteryChangeItronGallusWizardViewModel : WizardViewModel<IDeviceActivityPerformer>
    {
        public BatteryChangeItronGallusWizardViewModel(BatteryChangeForItronGallusViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer)
        {
            Parent = parent;
            ProvideSteps(CreateBatteryChangeSteps());
        }

        public new BatteryChangeForItronGallusViewModel Parent { get; protected set; }


        protected override void MoveToPreviousStep()
        {
            ClearStepsStatus();
            base.MoveToPreviousStep();
        }

        private List<WizardStep<IDeviceActivityPerformer>> CreateBatteryChangeSteps()
        {
            var vmStep1 = new BatteryChangeItronGallusCellStep1ViewModel(this, PropertyName, ExecutionController);
            vmStep1.Completed += wizardStep => MoveToNextStep();

            var vmStep2 = new BatteryChangeItronGallusCellStep2ViewModel(this, PropertyName, ExecutionController);

            return new List<WizardStep<IDeviceActivityPerformer>>()
            {
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep1, ViewType = typeof(BatteryChangeItronGallusCellStep1WriteUserControl) },
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep2, ViewType = typeof(BatteryChangeItronGallusCellStep2WriteUserControl) },
            };
        }

        public Batteries? WorkingBattery { get; set; }
    }

    public abstract class BatteryChangeItronGallusCellStepViewModelBase : WizardDeviceActivityStepViewModel
    {
        public BatteryChangeItronGallusCellStepViewModelBase(BatteryChangeItronGallusWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer, string displayName, SequenceModelParam sequenceID)
            : base(parent, propertyName, performer, displayName)
        {
            Parent = parent;
            SequenceID = sequenceID;
            CreateCommands();
        }

        public new BatteryChangeItronGallusWizardViewModel Parent { get; protected set; }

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

    public class BatteryChangeItronGallusCellStep1ViewModel : BatteryChangeItronGallusCellStepViewModelBase
    {
        public BatteryChangeItronGallusCellStep1ViewModel(BatteryChangeItronGallusWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
            : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeItronGallusCellStep1DisplayName"),
                    SequenceModelParam.SEQUENCE_ID_BATTERY_CHANGE_GRANT_AUTH)
        {
            Initialize();
        }

        protected void Initialize()
        {
            //var firstAndSecondBatteries = new Contracts.Devices.Batteries[] { Contracts.Devices.Batteries.First, Contracts.Devices.Batteries.Second };
            //Batteries = ObservableCollectionsHelper.UIBatteries(firstAndSecondBatteries);
            var secondBattery = new Contracts.Devices.Batteries[] { Contracts.Devices.Batteries.Second };
            Batteries = ObservableCollectionsHelper.UIBatteries(secondBattery);

            SelectedBattery = new ValueInfo<KVPair<Batteries, string>>(this, "SelectedBattery");
            SelectedBattery.ValueChanged += new EventHandler<EventArgs>(SelectedBattery_ValueChanged).MakeWeak(eh => SelectedBattery.ValueChanged -= eh);

            TotOperationDurationMinutes = new ValueInfo<ushort?>(this, "TotOperationDurationMinutes");

            SetupValidations();
            Validate();
        }

        protected void SetupValidations()
        {
            this.AddValidationForSelectedBattery(SelectedBattery);

            TotOperationDurationMinutesValidator = new IntRangeValidator() { MinValue = 1, MaxValue = ushort.MaxValue };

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
            settings.Add(SelectedBattery.Value.Key, new BatteryInfo(true));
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
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
            }
        }

        public ObservableCollectionEx<KVPair<Batteries, string>> Batteries { get; protected set; }

        public ValueInfo<KVPair<Batteries, string>> SelectedBattery { get; protected set; }

        public ValueInfo<ushort?> TotOperationDurationMinutes { get; protected set; }

        public IntRangeValidator TotOperationDurationMinutesValidator { get; protected set; }

        public RelayCommand BatteryChangeStartCommand { get; protected set; }

        protected override void CreateCommands()
        {
            BatteryChangeStartCommand = new RelayCommand(() => PerformProceed());
        }
    }

    public class BatteryChangeItronGallusCellStep2ViewModel : BatteryChangeItronGallusCellStepViewModelBase
    {
        public BatteryChangeItronGallusCellStep2ViewModel(BatteryChangeItronGallusWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
            : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeItronGallusCellStep2DisplayName"),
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