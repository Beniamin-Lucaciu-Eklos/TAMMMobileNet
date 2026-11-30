using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Common.Observable;
using RETIAMM.BL.Devices;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;

namespace RETIAMM.Device.Firmware
{
    public class FirmwareFromArchivePickerViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;

        public FirmwareFromArchivePickerViewModel()
            : this(null, null, null)
        {
        }

        public FirmwareFromArchivePickerViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            _workOrder = workOrder;
            Initialize();
            Bind();
            CreateCommands();
            EnsureMenuItems();
            AcceptChanges();
        }

        public ObservableCollectionEx<FirmwareVersion> FirmwareVersions { get; protected set; }
        public RETIAMMValueInfo<FirmwareVersion> SelectedFirmwareVersion { get; protected set; }

        protected override void Initialize()
        {
            FirmwareVersions = new ObservableCollectionEx<FirmwareVersion>();
            SelectedFirmwareVersion = new RETIAMMValueInfo<FirmwareVersion>(this, "SelectedFirmwareVersion");
            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
        }

        protected override void Bind()
        {
            base.Bind();
            IEnumerable<FirmwareVersion> dsFirmwareVersions = FirmwareVersionDB.SearchFor<FirmwareVersion>(App.UserContext.IDN, _workOrder.Device.Model.Name);
            FirmwareVersions.ClearAndAddRange(dsFirmwareVersions);

            Validate();
        }

        private void PerformFirmwareVersionSelection()
        {
            try
            {
                if (SelectedFirmwareVersion.Value != null)
                {
                    bool firmwareImageChosen = true;
                    if (!SelectedFirmwareVersion.Value.IsFirmwareImageDownloaded)
                    {
                        DeviceFirmwareDownloadFromServerCommand cmdFirmwareDownload = new DeviceFirmwareDownloadFromServerCommand
                            (_workOrder.Device.Model.Name, SelectedFirmwareVersion.Value.ImageFileName, () => true);

                        cmdFirmwareDownload.CommandCompleted += fv => firmwareImageChosen = fv != null;

                        cmdFirmwareDownload.Execute();
                    }

                    if (firmwareImageChosen)
                        RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.OK);
                }
                else
                    MessageBoxEx.ShowInformation(ResourcesHelper.MessageSelectionMandatory);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void PerformCancel()
        {
            try
            {
                ClearContent();
                RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.Cancel);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ClearContent()
        {
            SelectedFirmwareVersion.SetValue(null);
        }

        public RelayCommand SelectFirmwareVersionCommand { get; private set; }
        public RelayCommand CancelCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            SelectFirmwareVersionCommand = new RelayCommand(() => PerformFirmwareVersionSelection());
            CancelCommand = new RelayCommand(() => PerformCancel());
        }
    }
}