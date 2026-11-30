using RETIAMM.Common.Extensions;
using RETIAMM.Extensions;
using RETIAMM.Common;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.Controls.Calibration;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Wizard;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.ViewModels;
using System.Windows;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.ModernUI.Behaviors;
using RETIAMM.WorkOrder;
using RETIAMM.Contracts;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class MiniDLCalibrationViewModel : DeviceActivityWriteBaseViewModel
    {
        public MiniDLCalibrationViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.AdvancedSettings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            CalibrationWizard = new MiniDLCalibrationWizardViewModel(this, "CalibrationWizard", this);
            AcceptChanges();
        }

        public override bool Cancel()
        {
            return CalibrationWizard.Cancel();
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

        public MiniDLCalibrationWizardViewModel CalibrationWizard { get; protected set; }

        public class MiniDLCalibrationWizardViewModel : WizardViewModel<IDeviceActivityPerformer>
        {
            public MiniDLCalibrationWizardViewModel(ViewModelBase parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer)
            {
                ProvideSteps(CreateCalibrationSteps());
                IsFinishCommandAvailable = false;
            }

            protected override void FinishWizard()
            {
                try
                {
                    IsCalibrationStarted = false;
                    base.FinishWizard();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }

            public override bool Cancel()
            {
                bool canCancel = true;
                try
                {
                    if (IsCalibrationStarted)
                    {
                        if (MessageBoxEx.ShowQuestion(ResourcesHelper.FindResourceString("MessageAskToCancelCalibration"), ResourcesHelper.AppTitle) == MessageBoxResult.Yes)
                        {
                            var stepCancel = new MiniDLCalibrationCancelStepViewModel(this, FormatValidationPropertyWithParentPropertyName("MiniDLCalibrationCancelStepViewModel"), ExecutionController);
                            stepCancel.ProceedCommand.Execute();
                            base.Cancel();
                        }
                        else
                            canCancel = false;
                    }
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }

                return canCancel;
            }

            private bool _isCalibrationStarted;
            public bool IsCalibrationStarted
            {
                get { return _isCalibrationStarted; }
                set
                {
                    _isCalibrationStarted = value;
                    IsCancelCommandAvailable = _isCalibrationStarted;
                }
            }

            private List<WizardStep<IDeviceActivityPerformer>> CreateCalibrationSteps()
            {
                var vmStep1 = new MiniDLCalibrationStep1ViewModel(this, FormatValidationPropertyWithParentPropertyName("MiniDLCalibrationStep1ViewModel"), ExecutionController);
                vmStep1.Completed += wizardStep => MoveToNextStep();

                var vmStep2 = new MiniDLCalibrationStep2ViewModel(this, FormatValidationPropertyWithParentPropertyName("MiniDLCalibrationStep2ViewModel"), ExecutionController);
                vmStep2.Completed += wizardStep => MoveToNextStep();

                var vmStep3 = new MiniDLCalibrationStep3ViewModel(this, FormatValidationPropertyWithParentPropertyName("MiniDLCalibrationStep3ViewModel"), ExecutionController);
                vmStep3.Completed += wizardStep => MoveToNextStep();

                var vmStep4 = new MiniDLCalibrationStep4ViewModel(this, FormatValidationPropertyWithParentPropertyName("MiniDLCalibrationStep4ViewModel"), ExecutionController);
                vmStep4.Completed += wizardStep => FinishWizard();

                return new List<WizardStep<IDeviceActivityPerformer>>()
                {
                    new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep1, ViewType = typeof(MiniDLCalibrationStep1WriteUserControl) },
                    new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep2, ViewType = typeof(MiniDLCalibrationStep2AndStep3WriteUserControl) },

                    new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep3, ViewType = typeof(MiniDLCalibrationStep2AndStep3WriteUserControl) },
                    new WizardStep<IDeviceActivityPerformer>() { ViewModel = vmStep4, ViewType = typeof(MiniDLCalibrationStep4WriteUserControl) },
                };
            }
        }

        public abstract class MiniDLCalibrationStepViewModelBase : WizardDeviceActivityStepViewModel
        {
            protected SequenceModelParam _sequenceID;

            public MiniDLCalibrationStepViewModelBase(MiniDLCalibrationWizardViewModel parent, string propertyName,
                                                        IDeviceActivityPerformer performer, string displayName,
                                                        SequenceModelParam sequenceID)
                : base(parent, propertyName, performer, displayName)
            {
                Parent = parent;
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

            protected virtual void PerformProceed()
            {
                IsCompleted = IsValidStep = false;
                try
                {
                    ProceedResult result = Proceed(this);
                    IsValidStep = IsCompleted = result.Executed && result.AreAllCriticalOperationsSuccessfulOrUnapplicable;
                    if (IsCompleted)
                    {
                        Parent.IsCalibrationStarted = true;
                        OnCompleted();
                    }
                }
                catch (Exception ex)
                {
                    IsCompleted = IsValidStep = false;
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }

            public override void ReconciliateSequenceResult(SequenceModelParam sequenceID)
            {
                //don't reconciliate
            }

            public new MiniDLCalibrationWizardViewModel Parent { get; protected set; }

            public RelayCommand ProceedCommand { get; protected set; }

            protected override void CreateCommands()
            {
                ProceedCommand = new RelayCommand(() => PerformProceed());
            }
        }

        public class MiniDLCalibrationStep1ViewModel : MiniDLCalibrationStepViewModelBase
        {
            public MiniDLCalibrationStep1ViewModel(MiniDLCalibrationWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("MiniDLCalibrationModuleStep1DisplayName"),
                        SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_START)
            {
            }
        }

        public abstract class MiniDLCalibrationInsertPointBaseStepViewModel : MiniDLCalibrationStepViewModelBase
        {
            public MiniDLCalibrationInsertPointBaseStepViewModel(MiniDLCalibrationWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer,
                                                                    string displayName, SequenceModelParam sequenceID)
                : base(parent, propertyName, performer, displayName, sequenceID)
            {
                Initialize();
                Bind();
            }

            protected void Initialize()
            {
                CalibrationValueCaption = new ValueInfo<string>(this, "CalibrationValueCaption");
                Sensors = ObservableCollectionsHelper.UIMiniDLSensors();
                SelectedCalibrationSensor = new ValueInfo<KVPair<MiniDLSensors, string>>(this, "SelectedCalibrationSensor");
                CalibrationValueValidator = new FloatValidator();
                CalibrationValue = new ValueInfo<string>(this, "CalibrationValue");

                SetupValidations();
                Validate();
            }

            protected void SetupValidations()
            {
                this.AddValidationForSelectedCalibrationSensor(SelectedCalibrationSensor);
                this.AddValidationForCalibrationValue(CalibrationValue);
            }

            private void Bind()
            {
                var pressureUnitMeasures = ObservableCollectionsHelper.UIMiniDLUnitMeasuresForPressure();
                SelectedPressureUnitMeasure = pressureUnitMeasures.FirstOrDefault(x => x.Key == WorkOrder.Device.MiniDL.PressureUnit.Value);

                string calibrationValueCaption = string.Format("{0} ({1})", ResourcesHelper.FindResourceString("CalibrationValue"), SelectedPressureUnitMeasure.With(x => x.Value));
                CalibrationValueCaption.SetValue(calibrationValueCaption);

                Validate();
            }

            public override void OnSetupActivityForWriting()
            {
                base.OnSetupActivityForWriting();

                IDeviceValues values = Activity.ValuesForWriting;
                values.MiniDL.CalibrationSensor.SetValue(SelectedCalibrationSensor.Value.Key);
                values.MiniDL.CalibrationValue.SetValue(float.Parse(CalibrationValue.Value));
            }

            public override void Clear()
            {
                try
                {
                    SelectedCalibrationSensor.SetValue(null);
                    CalibrationValue.SetValue(null);
                    base.Clear();
                }
                catch (Exception ex)
                {
                    IsCompleted = IsValidStep = false;
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }

            public KVPair<UnitMeasures, string> SelectedPressureUnitMeasure { get; protected set; }

            public ValueInfo<string> CalibrationValueCaption { get; protected set; }

            public ObservableCollectionEx<KVPair<MiniDLSensors, string>> Sensors { get; protected set; }

            public ValueInfo<KVPair<MiniDLSensors, string>> SelectedCalibrationSensor { get; protected set; }

            public FloatValidator CalibrationValueValidator { get; set; }

            public ValueInfo<string> CalibrationValue { get; protected set; }
        }

        public class MiniDLCalibrationStep2ViewModel : MiniDLCalibrationInsertPointBaseStepViewModel
        {
            public MiniDLCalibrationStep2ViewModel(MiniDLCalibrationWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("MiniDLCalibrationModuleStep2DisplayName"),
                        SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_FIRST_POINT)
            {
            }
        }

        public class MiniDLCalibrationStep3ViewModel : MiniDLCalibrationInsertPointBaseStepViewModel
        {
            public MiniDLCalibrationStep3ViewModel(MiniDLCalibrationWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("MiniDLCalibrationModuleStep3DisplayName"),
                         SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_SECOND_POINT)
            {
            }
        }

        public class MiniDLCalibrationStep4ViewModel : MiniDLCalibrationStepViewModelBase
        {
            public MiniDLCalibrationStep4ViewModel(MiniDLCalibrationWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("MiniDLCalibrationModuleStep4DisplayName"),
                        SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_SAVE)
            {
            }
        }

        public class MiniDLCalibrationCancelStepViewModel : MiniDLCalibrationStepViewModelBase
        {
            public MiniDLCalibrationCancelStepViewModel(MiniDLCalibrationWizardViewModel parent, string propertyName, IDeviceActivityPerformer performer)
                : base(parent, propertyName, performer, ResourcesHelper.FindResourceString("MiniDLCalibrationModuleStep4DisplayName"),
                        SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_CANCEL)
            {
            }

            protected override void PerformProceed()
            {
                IsCompleted = IsValidStep = false;
                try
                {
                    ProceedResult result = Proceed(this);
                    IsValidStep = IsCompleted = result.Executed;
                }
                catch (Exception ex)
                {
                    IsCompleted = IsValidStep = false;
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
                finally
                {
                    Parent.IsCalibrationStarted = false;
                }
            }
        }
    }
}