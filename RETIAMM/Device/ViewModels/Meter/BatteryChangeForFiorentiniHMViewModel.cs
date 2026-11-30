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

namespace RETIAMM.Device.ViewModels.Meter
{
    public class BatteryChangeForFiorentiniHMViewModel : BatteryChangeForMeterViewModelBase
    {
        public BatteryChangeForFiorentiniHMViewModel(WorkOrderPerformViewModel parent)
            : base(parent)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            PrimaryBatteryChangeFiorentiniHMWizard = new PrimaryBatteryChangeFiorentiniHMWizardViewModel(this, "PrimaryBatteryChangeFiorentiniHMWizard", this);
            CommModuleBatteryChangeFiorentiniHMWizard = new CommModuleBatteryChangeFiorentiniHMWizardViewModel(this, "CommModuleBatteryChangeFiorentiniHMWizard");
        }

        public PrimaryBatteryChangeFiorentiniHMWizardViewModel PrimaryBatteryChangeFiorentiniHMWizard { get; protected set; }

        public CommModuleBatteryChangeFiorentiniHMWizardViewModel CommModuleBatteryChangeFiorentiniHMWizard { get; protected set; }

        public class PrimaryBatteryChangeFiorentiniHMWizardViewModel : WizardViewModel<IDeviceActivityPerformer>
        {
            public PrimaryBatteryChangeFiorentiniHMWizardViewModel(ViewModelBase parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer)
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
                var vmStep1 = new PrimaryBatteryChangeFiorentiniHMStep1ViewModel(this, PropertyName, ExecutionController);
                vmStep1.Completed += wizardStep => MoveToNextStep();

                var vmStep2 = new PrimaryBatteryChangeFiorentiniHMStep2ViewModel(this, PropertyName, ExecutionController);

                return new List<WizardStep<IDeviceActivityPerformer>>()
                {
                    new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep1, ViewType = typeof(BatteryChangeFiorentiniHMPrimaryStep1WriteUserControl) },
                    new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep2, ViewType = typeof(BatteryChangeFiorentiniHMPrimaryStep2WriteUserControl) },
                };
            }
        }

        public abstract class PrimaryBatteryChangeFiorentiniHMStepViewModelBase : WizardDeviceActivityStepViewModel
        {
            private SequenceModelParam _sequenceID;

            public PrimaryBatteryChangeFiorentiniHMStepViewModelBase(PrimaryBatteryChangeFiorentiniHMWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer, string displayName, SequenceModelParam sequenceID)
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

                IDeviceValues values = Activity.ValuesForWriting;

                values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
                values.BatteryChangeSettings.Value.Add(Batteries.M1, new BatteryInfo(true));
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

        public class PrimaryBatteryChangeFiorentiniHMStep1ViewModel : PrimaryBatteryChangeFiorentiniHMStepViewModelBase
        {
            public PrimaryBatteryChangeFiorentiniHMStep1ViewModel(PrimaryBatteryChangeFiorentiniHMWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangePrimaryModuleStep1DisplayName"),
                      SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_PRIMARY_BATTERY_CHANGE_START)
            {
            }

            public RelayCommand PrimaryBatteryChangeStartCommand { get; protected set; }

            protected override void CreateCommands()
            {
                PrimaryBatteryChangeStartCommand = new RelayCommand(() => PerformProceed());
            }

            public override void ReconciliateSequenceResult(SequenceModelParam sequenceID)
            {
                //don't reconciliate in this step
            }
        }

        public class PrimaryBatteryChangeFiorentiniHMStep2ViewModel : PrimaryBatteryChangeFiorentiniHMStepViewModelBase
        {
            public PrimaryBatteryChangeFiorentiniHMStep2ViewModel(PrimaryBatteryChangeFiorentiniHMWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangePrimaryModuleStep2DisplayName"),
                      SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_PRIMARY_BATTERY_CHANGE_INITIALIZE)
            {
            }

            public RelayCommand PrimaryBatteryChangeInitializeCommand { get; protected set; }

            protected override void CreateCommands()
            {
                PrimaryBatteryChangeInitializeCommand = new RelayCommand(() => PerformProceed());
            }
        }

        public class CommModuleBatteryChangeFiorentiniHMWizardViewModel : WizardViewModel<IDeviceActivityPerformer>
        {
            public CommModuleBatteryChangeFiorentiniHMWizardViewModel(BatteryChangeForFiorentiniHMViewModel parent, string propertyName)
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
                var vmStep1 = new CommModuleBatteryChangeFiorentiniHMStep1ViewModel(this, PropertyName, ExecutionController);
                vmStep1.Completed += wizardStep => MoveToNextStep();

                var vmStep2 = new CommModuleBatteryChangeFiorentiniHMStep2ViewModel(this, PropertyName, ExecutionController);

                return new List<WizardStep<IDeviceActivityPerformer>>()
            {
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep1, ViewType = typeof(BatteryChangeFiorentiniHMCommModuleStep1WriteUserControl) },
                new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep2, ViewType = typeof(BatteryChangeFiorentiniHMCommModuleStep2WriteUserControl) },
            };
            }
        }

        public abstract class CommModuleBatteryChangeFiorentiniHMStepViewModelBase : WizardDeviceActivityStepViewModel
        {
            private SequenceModelParam _sequenceID;

            public CommModuleBatteryChangeFiorentiniHMStepViewModelBase(CommModuleBatteryChangeFiorentiniHMWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer, string displayName, SequenceModelParam sequenceID)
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

                IDeviceValues values = Activity.ValuesForWriting;

                values.BatteryChangeSettings.SetValue(new BatteryChangeSettings());
                values.BatteryChangeSettings.Value.Add(Batteries.M4, new BatteryInfo(true));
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

        public class CommModuleBatteryChangeFiorentiniHMStep1ViewModel : CommModuleBatteryChangeFiorentiniHMStepViewModelBase
        {
            public CommModuleBatteryChangeFiorentiniHMStep1ViewModel(CommModuleBatteryChangeFiorentiniHMWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeCommunicationModuleStep1DisplayName"),
                      SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_START)
            {
            }

            public RelayCommand CommModuleBatteryChangeStartCommand { get; protected set; }

            protected override void CreateCommands()
            {
                CommModuleBatteryChangeStartCommand = new RelayCommand(() => PerformProceed());
            }

            public override void ReconciliateSequenceResult(SequenceModelParam sequenceID)
            {
                //don't reconciliate in this step
            }
        }

        public class CommModuleBatteryChangeFiorentiniHMStep2ViewModel : CommModuleBatteryChangeFiorentiniHMStepViewModelBase
        {
            public CommModuleBatteryChangeFiorentiniHMStep2ViewModel(CommModuleBatteryChangeFiorentiniHMWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("BatteryChangeCommunicationModuleStep2DisplayName"),
                      SequenceModelParam.SEQUENCE_ID_FIORENTINI_HM_COMM_MODULE_BATTERY_CHANGE_INITIALIZE)
            {
            }

            public RelayCommand CommModuleBatteryChangeInitializeCommand { get; protected set; }

            protected override void CreateCommands()
            {
                CommModuleBatteryChangeInitializeCommand = new RelayCommand(() => PerformProceed());
            }
        }
    }
}