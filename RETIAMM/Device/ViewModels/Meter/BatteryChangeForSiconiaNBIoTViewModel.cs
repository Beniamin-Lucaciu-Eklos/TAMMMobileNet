using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls.Batteries;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.MVVM.Wizard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.WorkOrder;
using RETIAMM.Common.IValue;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.Extensions;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForSiconiaNBIoTViewModel : BatteryChangeForMeterViewModelBase
    {
        public BatteryChangeForSiconiaNBIoTViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            CommModuleBatteryChangeSiconiaNBIoTWizard = new CommModuleBatteryChangeSiconiaNBIoTWizardViewModel(this, "CommModuleBatteryChangeSiconiaNBIoTWizard");
        }

        public CommModuleBatteryChangeSiconiaNBIoTWizardViewModel CommModuleBatteryChangeSiconiaNBIoTWizard { get; protected set; }      

        public class CommModuleBatteryChangeSiconiaNBIoTWizardViewModel : WizardViewModel<IDeviceActivityPerformer>
        {
            public CommModuleBatteryChangeSiconiaNBIoTWizardViewModel(BatteryChangeForSiconiaNBIoTViewModel parent, string propertyName)
                : base(parent, propertyName, parent)
            {
                ProvideSteps(CreateBatteryChangeSteps());
            }

            protected override void MoveToPreviousStep()
            {
                ClearStepsStatus();
                base.MoveToPreviousStep();
            }

            private List<WizardStep<IDeviceActivityPerformer>> CreateBatteryChangeSteps()
            {
                var vmStep1 = new CommModuleBatteryChangeSiconiaNBIoTStep1ViewModel(this, PropertyName, ExecutionController);
                vmStep1.Completed += wizardStep => MoveToNextStep();

                var vmStep2 = new CommModuleBatteryChangeSiconiaNBIoTStep2ViewModel(this, PropertyName, ExecutionController);

                return new List<WizardStep<IDeviceActivityPerformer>>()
            {
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep1, ViewType = typeof(BatteryChangeSiconiaNBIoTCommModuleStep1WriteUserControl) },
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep2, ViewType = typeof(BatteryChangeSiconiaNBIoTCommModuleStep2WriteUserControl) },
            };
            }
        }

        public abstract class CommModuleBatteryChangeSiconiaNBIoTStepViewModelBase : WizardDeviceActivityStepViewModel
        {
            private SequenceModelParam _sequenceID;

            public CommModuleBatteryChangeSiconiaNBIoTStepViewModelBase(CommModuleBatteryChangeSiconiaNBIoTWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer, string displayName, SequenceModelParam sequenceID)
                : base(parent, propertyName, performer, displayName)
            {
                _sequenceID = sequenceID;
                CreateCommands();
            }

            public override IDeviceSequence PrepareActivitySequenceForWriting()
            {
                IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(_sequenceID);
                Activity.ClearSequence(sequence.ID, true);
                return sequence;
            }

            public override void OnSetupActivityForWriting()
            {
                base.OnSetupActivityForWriting();               
            }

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

        public class CommModuleBatteryChangeSiconiaNBIoTStep1ViewModel : CommModuleBatteryChangeSiconiaNBIoTStepViewModelBase, IPendingCapable
        {
            public CommModuleBatteryChangeSiconiaNBIoTStep1ViewModel(CommModuleBatteryChangeSiconiaNBIoTWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeCommunicationModuleStep1DisplayName"),
                      SequenceModelParam.SEQUENCE_ID_SICONIA_NBIoT_COMM_MODULE_BATTERY_CHANGE_START)
            {
                Initialize();
            }

            protected void Initialize()
            {
                TotOperationDurationMinutes = new ValueInfo<ushort?>(this, "TotOperationDurationMinutes");
                TotOperationDurationMinutesValidator = new IntRangeValidator { MinValue = 1, MaxValue = int.MaxValue };

                SetupValidations();
                Validate();
            }

            protected void SetupValidations()
            {
                this.AddValidationForTotOperationDurationMinutes(TotOperationDurationMinutes);
            }

            public RelayCommand CommModuleBatteryChangeStartCommand { get; protected set; }

            public ValueInfo<ushort?> TotOperationDurationMinutes { get; protected set; }

            public IntRangeValidator TotOperationDurationMinutesValidator { get; protected set; }

            protected override void CreateCommands()
            {
                CommModuleBatteryChangeStartCommand = new RelayCommand(() => PerformProceed());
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
                                isActivityEndingCommandAllowed: false,
                                vmActivity: this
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
        }

        public class CommModuleBatteryChangeSiconiaNBIoTStep2ViewModel : CommModuleBatteryChangeSiconiaNBIoTStepViewModelBase
        {
            public CommModuleBatteryChangeSiconiaNBIoTStep2ViewModel(CommModuleBatteryChangeSiconiaNBIoTWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeCommunicationModuleStep2DisplayName"),
                      SequenceModelParam.SEQUENCE_ID_SICONIA_NBIoT_COMM_MODULE_BATTERY_CHANGE_INITIALIZE)
            {
                Initialize();
            }

            protected void Initialize()
            {
                BatteryCapacity = new ValueInfo<int?>(this, "BatteryCapacity");

                int? batteryCapacity = null;
                batteryCapacity = WorkOrder.Device.Battery1.Value.With(x => x.InitialCapacity);
                BatteryCapacity.SetValue(batteryCapacity);

                SetupValidations();
                Validate();
            }

            protected void SetupValidations()
            {
                CapacityValidator = new IntRangeValidator { MinValue = 1, MaxValue = int.MaxValue };

                this.AddValidationForBatteryCapacity(BatteryCapacity);
            }

            public RelayCommand CommModuleBatteryChangeInitializeCommand { get; protected set; }

            public ValueInfo<int?> BatteryCapacity { get; protected set; }

            public IntRangeValidator CapacityValidator { get; protected set; }

            protected override void CreateCommands()
            {
                CommModuleBatteryChangeInitializeCommand = new RelayCommand(() => PerformProceed());
            }
        }
    }
}