using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Menu;
using System;

namespace RETIAMM.Device
{
    public class DeviceOperationsOutcomeViewModel : RETIAMMViewModelBase
    {
        private ProceedEventArgs _eExecutionResult;

        private IDeviceOperation _opeCommunicationTest;
        private bool _hasOnlyCommunicationTestInSequence;

        public DeviceOperationsOutcomeViewModel()
            : this(null, null, null)
        {
        }

        public DeviceOperationsOutcomeViewModel(RETIAMMViewModelBase parent, string propertyName, ProceedEventArgs eExecutionResult)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            _eExecutionResult = eExecutionResult;
            Sequence = _eExecutionResult.Activity.CurrentSequence;
            _opeCommunicationTest = null;
            _hasOnlyCommunicationTestInSequence = false;
            Initialize();
            Bind();
            CreateCommands();
            EnsureMenuItems();
        }

        protected override void Initialize()
        {
            HeaderIcon = ResourcesHelper.ImageHeaderDeviceOperations;

            IsAuxiliaryCommandAvailable = new RETIAMMValueInfo<bool>(this, "IsAuxiliaryCommandAvailable");
            AuxiliaryCommandText = new RETIAMMValueInfo<string>(this, "AuxiliaryCommandText");

            ActivityWarning = new ActivityWarningViewModel();

            IsDeviceOperationsPartVisible = new RETIAMMValueInfo<bool>(this, "IsDeviceOperationsPartVisible");
            IsCommunicationTestPartVisible = new RETIAMMValueInfo<bool>(this, "IsCommunicationTestPartVisible");
            IsUniTSMonitoringVisible = new RETIAMMValueInfo<bool>(this, "IsUniTSMonitoringVisible");

            UnitsMonitoringCommunicationData = new UnitsMonitoringCommunicationDataViewModel();
        }

        protected override void Bind()
        {
            base.Bind();

            if (_eExecutionResult.AuxiliaryAction != null)
            {
                AuxiliaryCommandText.SetValue(_eExecutionResult.AuxiliaryActionText);
                AuxiliaryCommandAction = _eExecutionResult.AuxiliaryAction;
                IsAuxiliaryCommandAvailable.SetValue(true);
            }

            IDeviceSequence currentSequence = _eExecutionResult.Activity.CurrentSequence;

            _opeCommunicationTest = currentSequence.GetCommunicationTestOperation();
            _hasOnlyCommunicationTestInSequence = currentSequence.TotalOperationsCount == 1 && _opeCommunicationTest != null;

            IsDeviceOperationsPartVisible.SetValue(!_hasOnlyCommunicationTestInSequence);
            IsCommunicationTestPartVisible.SetValue(_opeCommunicationTest != null);
            IsUniTSMonitoringVisible.SetValue(_eExecutionResult.Activity.Device.Model.Supports(UIModelParam.MONITORING_COMMUNICATION_DATA));

            if (_opeCommunicationTest != null && IsUniTSMonitoringVisible.Value)
            {
                UnitsMonitoringCommunicationData.Bind(_eExecutionResult);
            }
        }

        public IDeviceSequence Sequence { get; private set; }

        public string Outcome { get { return GetOutComeMessage(); } }

        private string GetOutComeMessage()
        {
            string outComeMessage = string.Empty;

            if (_hasOnlyCommunicationTestInSequence && _opeCommunicationTest != null)
            {
                outComeMessage = _opeCommunicationTest.ResultDescription;
            }
            else if (Sequence.SuccessfulOrUnapplicableOperations.Count == Sequence.TotalOperationsCount)
                outComeMessage = ResourcesHelper.FindResourceString("WorkOrderPerformedSuccessfully");
            else if (Sequence.FailedOperations.Count == Sequence.TotalOperationsCount)
                outComeMessage = ResourcesHelper.FindResourceString("UnablePerfomEntireWorkOrder");
            else if (Sequence.SuccessfulOrUnapplicableOperations.Count > 0 && Sequence.SuccessfulOrUnapplicableOperations.Count < Sequence.TotalOperationsCount)
                outComeMessage = ResourcesHelper.FindResourceString("UnablePerfomPartOfWorkOrder");

            return outComeMessage;
        }

        private void PerformAuxiliaryAction()
        {
            try
            {
                RaiseCloseRequest(MVVM.Views.CloseViewResult.OK);
                AuxiliaryCommandAction();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void ShowActivityWarning(string description)
        {
            try
            {
                ActivityWarning.Description.Value = description;
                ActivityWarning.IsActive.Value = true;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public void HideActivityWarning()
        {
            try
            {
                ActivityWarning.IsActive.Value = false;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RelayCommand AuxiliaryCommand { get; protected set; }

        public RETIAMMValueInfo<bool> IsAuxiliaryCommandAvailable { get; protected set; }

        public RETIAMMValueInfo<string> AuxiliaryCommandText { get; protected set; }

        private Action AuxiliaryCommandAction { get; set; }

        public ActivityWarningViewModel ActivityWarning { get; private set; }

        public RETIAMMValueInfo<bool> IsDeviceOperationsPartVisible { get; protected set; }

        public RETIAMMValueInfo<bool> IsCommunicationTestPartVisible { get; protected set; }

        public RETIAMMValueInfo<bool> IsUniTSMonitoringVisible { get; protected set; }

        public UnitsMonitoringCommunicationDataViewModel UnitsMonitoringCommunicationData { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            AuxiliaryCommand = new RelayCommand(() => PerformAuxiliaryAction());
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupDotsMenuBarItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = base.SetupDotsMenuBarItems();

            childMenuItems.Insert(0, new ConfigurationViewMenuItem(this, () => true));

            return childMenuItems;
        }
    }
}
