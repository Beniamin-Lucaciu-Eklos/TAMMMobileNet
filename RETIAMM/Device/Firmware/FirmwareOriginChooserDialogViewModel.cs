using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.BL.WorkOrder;
using RETIAMM.CustomUI.OpenFileDialog;
using RETIAMM.Helpers;

namespace RETIAMM.Device.Firmware
{
    public class FirmwareOriginChooserDialogViewModel : RETIAMMViewModelBase
    {
        private BLWorkOrder _workOrder;
        public FirmwareOriginChooserDialogViewModel()
            : this(null, null, null)
        {
        }

        public FirmwareOriginChooserDialogViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            try
            {
                this._workOrder = workOrder;
                Initialize();

                Bind();
                CreateCommands();
                EnsureMenuItems();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected override void Initialize()
        {
            HeaderIcon = ResourcesHelper.ImageFirmwareOriginChooser;
        }

        public string SelectedimagePathFileName { get; protected set; }

        public RelayCommand FileSystemOriginCommand { get; protected set; }
        public RelayCommand ArchiveOriginCommand { get; protected set; }
        public RelayCommand CancelCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            FileSystemOriginCommand = new RelayCommand(() => SelectFirmwareFromFileSystem());
            ArchiveOriginCommand = new RelayCommand(() => SelectFirmwareFromArchive());
            CancelCommand = new RelayCommand(() => RaiseCloseRequest(RETIAMM.MVVM.Views.CloseViewResult.Cancel));
        }

        private void SelectFirmwareFromFileSystem()
        {
            try
            {
                OpenDialogViewModel vmOpenDialogViewModel = this.BrowseForFile(false, Contracts.FileTypes.AllFiles);
                SelectedimagePathFileName = GuiHelper.GetSelectedFilePathFromOpenDialog(vmOpenDialogViewModel);
                RaiseCloseRequest(vmOpenDialogViewModel.CloseViewResult);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void SelectFirmwareFromArchive()
        {
            try
            {
                using (FirmwareFromArchivePickerViewModel vmFirmwareFromArchivePickerViewModel = new FirmwareFromArchivePickerViewModel(null, null, this._workOrder))
                {
                    WindowHelper.ShowDialog<FirmwareFromArchivePicker, FirmwareFromArchivePickerViewModel>(vmFirmwareFromArchivePickerViewModel);
                    this.SelectedimagePathFileName = vmFirmwareFromArchivePickerViewModel.SelectedFirmwareVersion.Value.With(x => x.ImagePathFileName);
                    RaiseCloseRequest(vmFirmwareFromArchivePickerViewModel.CloseViewResult);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }
    }

    public enum FirmwareOrigins
    {
        FileSystemOrigin,
        ArchiveOrigin
    }
}
