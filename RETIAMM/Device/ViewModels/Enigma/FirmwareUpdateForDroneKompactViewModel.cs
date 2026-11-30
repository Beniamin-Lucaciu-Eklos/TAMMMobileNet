using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Views;
using System.IO;
using RETIAMM.Contracts.Apm;
using RETIAMM.Device.Firmware;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices.Enigma;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.WorkOrder;
using System.Windows;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.IValue;
using System.Text.RegularExpressions;

namespace RETIAMM.Device.ViewModels.Enigma
{
    public class FirmwareUpdateForDroneKompactViewModel : DeviceActivityWriteBaseViewModel
    {
        private bool _isRestoringPreviousFirmwareVersion;

        public FirmwareUpdateForDroneKompactViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.FirmwareUpdate, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            LastUploadFirmwareStatus = new DeviceValueInfo<string>(this, "LastUploadFirmwareStatus", vi => new DeviceDefaultBehavior(vi));

            ImageFileName = new RETIAMMValueInfo<string>(this, "ImageFileName");

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            List<DeviceAssociationType> associationTypes = new List<DeviceAssociationType>();

            if (WorkOrder.Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_IM))
                associationTypes.Add(DeviceAssociationType.InstallerMaintainer);

            if (WorkOrder.Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_MG))
                associationTypes.Add(DeviceAssociationType.Management);
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForImageFileName(ImageFileName);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            var enigmaValues = Device.Enigma;

            string lastUploadFirmwareStatusDescription = ContractsResources.GetLocalizedDBDescription(enigmaValues.FirmwareUploadStatus.Value);
            LastUploadFirmwareStatus.SetValue(lastUploadFirmwareStatusDescription);
            LastUploadFirmwareStatus.Behavior.Description = lastUploadFirmwareStatusDescription;

            ImageFileName.SetValue(activityDB.FileName.Value);
            ImagePathFileName = activityDB.FileName.Value;

            if (!RETIAMMDebug.DEBUG_FILL_FIRMWARE_WITH_DUMMY_DATA)
            {
                BindImageFile(null);
            }
            else
            {
                BindImageFile(@"C:\Dev\RetiNet Trespass\Docs\RetiAMM.Mobile\Firmware\Drone Kompact\DKT_target_fw\DKT_target_fw_0.1.19.bin");
            }

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        private void BindImageFile(string pathFileName)
        {
            if (!pathFileName.IsNullOrEmpty())
            {
                ImagePathFileName = pathFileName;
                ImageFileName.SetValue(Path.GetFileName(pathFileName));
            }
        }

        private void AskUserForImageFile()
        {
            try
            {
                CloseViewResult closeResult;

                using (FirmwareOriginChooserDialogViewModel vmFirmwareOriginChooserDialogViewModel = new FirmwareOriginChooserDialogViewModel(null, null, WorkOrder))
                {
                    WindowHelper.ShowDialog<FirmwareOriginChooserDialog, FirmwareOriginChooserDialogViewModel>(vmFirmwareOriginChooserDialogViewModel);

                    closeResult = vmFirmwareOriginChooserDialogViewModel.CloseViewResult;
                    if (closeResult == CloseViewResult.OK)
                    {
                        string pathFileName = vmFirmwareOriginChooserDialogViewModel.SelectedimagePathFileName;
                        BindImageFile(pathFileName);
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void RestorePreviousFirmwareVersion()
        {
            try
            {
                MessageBoxResult result = MessageBoxEx.ShowQuestion(ResourcesHelper.FindResourceString("MessageAskRestorePreviousFirmwareVersion"), this.HeaderTitle);
                if (result == MessageBoxResult.Yes)
                {
                    _isRestoringPreviousFirmwareVersion = true;
                    Proceed(this);
                    Bind();
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
            finally
            {
                _isRestoringPreviousFirmwareVersion = false;
            }
        }

        public override IValueInfoValidationStatus Validate()
        {
            if (!_isRestoringPreviousFirmwareVersion)
                return base.Validate();
            else
                return new SuccessfullValidationStatus();
        }

        public override ProceedResult Proceed(IDeviceActivityPerformer performer)
        {
            try
            {
                var result = base.Proceed(performer);
                Bind();
                return result;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
                return new ProceedResult();
            }
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            SequenceModelParam smp = !_isRestoringPreviousFirmwareVersion
                                        ? SequenceModelParam.SEQUENCE_DEFAULT
                                        : SequenceModelParam.SEQUENCE_PREVIOUS_FIRMWARE_RESTORE;
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(smp);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            IDevice device = WorkOrder.Device;

            values.FirmwareImagePathFileName.SetValue(ImagePathFileName);
            values.Enigma.FirmwareToBeUploaded.SetValue(new EnigmaFirmwareToBeUploaded());
        }

        public override void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest)
        {
            AppDispatcher.Invoke(new Action(() =>
            {
                string message = ResourcesHelper.FindResourceString("MessageEnigmaRestartAfterFirmwareActivationConfirm");
                using (FirmwareActivateConfirmationViewModel vmConfirmation = new FirmwareActivateConfirmationViewModel(this, "FirmwareActivateConfirmation", message, false))
                {
                    WindowHelper.ShowDialog<FirmwareActivateConfirmation, FirmwareActivateConfirmationViewModel>(vmConfirmation);
                    eProgressRequest.CanContinue = vmConfirmation.IsConfirmed;
                }
            }));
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

        public DeviceValueInfo<string> LastUploadFirmwareStatus { get; protected set; }

        public RETIAMMValueInfo<string> ImageFileName { get; set; }
        public string ImagePathFileName { get; set; }

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            e.IsSkipIdentification = true;
        }

        public RelayCommand ImagePickerCommand { get; protected set; }

        public RelayCommand RestorePreviousFirmwareVersionCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ImagePickerCommand = new RelayCommand(() => AskUserForImageFile());
            RestorePreviousFirmwareVersionCommand = new RelayCommand(() => RestorePreviousFirmwareVersion());
        }
    }
}