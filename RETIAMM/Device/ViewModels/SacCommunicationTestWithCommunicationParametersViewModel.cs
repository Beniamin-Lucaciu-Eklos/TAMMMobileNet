using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Commands;
using System;

namespace RETIAMM.Device.ViewModels
{
    public class SacCommunicationTestWithCommunicationParametersViewModel : RETIAMMViewModelBase
    {
        private readonly BLWorkOrder _workOrder;

        public SacCommunicationTestWithCommunicationParametersViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, false)
        {
            _workOrder = workOrder;
            Initialize();
            SetupValidations();
            CreateCommands();
            Bind();
        }

        protected override void Initialize()
        {
            SelectedManualCommunicationDelay = new RETIAMMValueInfo<ushort?>(this, "SelectedManualCommunicationDelay");
            SelectedManualCommunicationPushIndex = new RETIAMMValueInfo<KVPair<byte?, string>>(this, "SelectedManualCommunicationPushIndex");

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            ManualCommunicationPushIndexes = ObservableCollectionsHelper.UIManualCommunicationPushIndexes();
        }

        protected void SetupValidations()
        {
            this.AddValidationForManualCommunicationDelay(SelectedManualCommunicationDelay, () => _workOrder);

            this.AddValidationForSelectedManualCommunicationPushIndex(SelectedManualCommunicationPushIndex, () => _workOrder);
        }

        protected override void Bind()
        {
            base.Bind();

            Validate();
        }

        public void OnSetupActivityForWriting(IDeviceValues values)
        {
            values.SacCommunicationTestWithCommunicationParameterManualDelay.SetValue(SelectedManualCommunicationDelay.Value);
            values.SacCommunicationTestWithCommunicationParameterManualPushIndex.SetValue(SelectedManualCommunicationPushIndex.Value.Key);
        }

        public RETIAMMValueInfo<ushort?> SelectedManualCommunicationDelay { get; protected set; }

        public RETIAMMValueInfo<KVPair<byte?, string>> SelectedManualCommunicationPushIndex { get; protected set; }

        public ObservableCollectionEx<KVPair<byte?, string>> ManualCommunicationPushIndexes { get; protected set; }

        public RelayCommand StartCommunicationTestCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            StartCommunicationTestCommand = new RelayCommand(() => ExecuteStartCommunicationTest());
        }

        private void ExecuteStartCommunicationTest()
        {
            try
            {
                IValueInfoValidationStatus validationStatus = Validate();
                if (validationStatus.IsValid)
                {
                    RaiseCloseRequest(MVVM.Views.CloseViewResult.OK);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }
}
