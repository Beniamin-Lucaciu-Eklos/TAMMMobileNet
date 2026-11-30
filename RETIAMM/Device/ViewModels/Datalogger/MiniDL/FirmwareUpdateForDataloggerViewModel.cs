using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Import;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using RETIAMM.MVVM.Views;
using System.IO;
using RETIAMM.Device.Firmware;
using System.Globalization;
using RETIAMM.WorkOrder;
using RETIAMM.Contracts;

namespace RETIAMM.Device.ViewModels.Datalogger
{
    public class FirmwareUpdateForDataloggerViewModel : DeviceActivityWriteBaseViewModel
    {
        public FirmwareUpdateForDataloggerViewModel(WorkOrderPerformViewModel parent, string propertyName)
            : base(parent, DeviceActivityCauses.FirmwareUpdate, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            FirmwareLImageFileName = new RETIAMMValueInfo<string>(this, "FirmwareLImageFileName");
            FirmwareLImageFileName.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Left);
            FirmwareLImagePathFileName = new RETIAMMValueInfo<string>(this, "FirmwareLImagePathFileName");
            FirmwareVersionL = new DeviceValueInfo<string>(this, "FirmwareVersionL", vi => new DeviceDefaultBehavior(vi));

            FirmwareHImageFileName = new RETIAMMValueInfo<string>(this, "FirmwareHImageFileName");
            FirmwareHImageFileName.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Left);
            FirmwareHImagePathFileName = new RETIAMMValueInfo<string>(this, "FirmwareHImagePathFileName");
            FirmwareVersionH = new DeviceValueInfo<string>(this, "FirmwareVersionH", vi => new DeviceDefaultBehavior(vi));
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForFirmwareLImageFileName(FirmwareLImageFileName, IsFirmwareLImageChosen, IsFirmwareLImageAppropriated, IsFirmwareHImageChosen);

            this.AddValidationForFatal(() => FirmwareHImageFileName)
                .When(() => !IsFirmwareHImageChosen())
                .ExceptWhen(() => IsFirmwareLImageChosen());

            this.AddValidationForFatal(() => FirmwareHImageFileName)
                .When(() => IsFirmwareHImageChosen() && !IsFirmwareHImageAppropriated())
                .UseBrokenDescription(() => ResourcesHelper.FindResourceString("InvalidFirmwareImageFileForFirmwareH"));
        }

        private bool IsFirmwareLImageChosen()
        {
            return !FirmwareLImageFileName.Value.IsNullOrEmpty();
        }

        private bool IsFirmwareLImageAppropriated()
        {
            if (FirmwareLImagePathFileName.Value.IsNullOrEmpty())
                return false;

            MiniDLFirmwareImageInfo imageInfo = MiniDLFirmwareImageInfo.FromFile(FirmwareLImagePathFileName.Value);
            return imageInfo != null && imageInfo.CPU == MiniDLImageCPU.L;
        }

        private bool IsFirmwareHImageChosen()
        {
            return !FirmwareHImageFileName.Value.IsNullOrEmpty();
        }

        private bool IsFirmwareHImageAppropriated()
        {
            if (FirmwareHImagePathFileName.Value.IsNullOrEmpty())
                return false;

            MiniDLFirmwareImageInfo imageInfo = MiniDLFirmwareImageInfo.FromFile(FirmwareHImagePathFileName.Value);
            return imageInfo != null && imageInfo.CPU == MiniDLImageCPU.H;
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            if (!RETIAMMDebug.DEBUG_FILL_FIRMWARE_WITH_DUMMY_DATA)
            {
                BindImageFile(null, false);
                BindImageFile(null, true);
            }
            else
            {
                BindImageFile(@"C:\Users\gbondi\OneDrive - TERRANOVA SRL\Documenti\Docs\RetiAMM.Mobile\Devices\Fiorentini MiniDL\Firmware\emini_l_DL-btl-1.5.bin", false);
                BindImageFile(@"C:\Users\gbondi\OneDrive - TERRANOVA SRL\Documenti\Docs\RetiAMM.Mobile\Devices\Fiorentini MiniDL\Firmware\emini_h_DL-btl-1.10.bin", true);
            }

            Validate();
        }

        private void BindImageFile(string pathFileName, bool isLOrH)
        {
            RETIAMMValueInfo<string> firmwareImagePathFileName;
            RETIAMMValueInfo<string> firmwareImageFileName;
            DeviceValueInfo<string> firmwareVersion;

            if (isLOrH)
            {
                firmwareImagePathFileName = FirmwareHImagePathFileName;
                firmwareImageFileName = FirmwareHImageFileName;
                firmwareVersion = FirmwareVersionH;
            }
            else
            {
                firmwareImagePathFileName = FirmwareLImagePathFileName;
                firmwareImageFileName = FirmwareLImageFileName;
                firmwareVersion = FirmwareVersionL;
            }

            if (!pathFileName.IsNullOrEmpty())
            {
                firmwareImagePathFileName.SetValue(pathFileName);
                firmwareImageFileName.SetValue(Path.GetFileName(pathFileName));

                MiniDLFirmwareImageInfo imageInfo = MiniDLFirmwareImageInfo.FromFile(pathFileName);
                if (imageInfo != null)
                {
                    firmwareVersion.SetValue(string.Format(CultureInfo.InvariantCulture, "{0:00}.{1:00}", imageInfo.Major, imageInfo.Minor));
                    firmwareVersion.Behavior.Description = firmwareVersion.Value;
                }
                else
                    firmwareVersion.SetValue(null);
            }
            else
            {
                firmwareImagePathFileName.SetValue(null);
                firmwareImageFileName.SetValue(null);
                firmwareVersion.SetValue(null);
            }

            if (isLOrH)
                FirmwareLImageFileName.ValidationContext.Validate(FirmwareLImageFileName.PropertyName, FirmwareLImageFileName);
            else
                FirmwareHImageFileName.ValidationContext.Validate(FirmwareHImageFileName.PropertyName, FirmwareHImageFileName);
        }

        private void AskUserForImageFile(bool isLOrH)
        {
            try
            {
                using (FirmwareOriginChooserDialogViewModel vmFirmwareOriginChooserDialog = new FirmwareOriginChooserDialogViewModel(null, null, this.WorkOrder))
                {
                    string pathFileName = null;

                    WindowHelper.ShowDialog<FirmwareOriginChooserDialog, FirmwareOriginChooserDialogViewModel>(vmFirmwareOriginChooserDialog);
                    if (vmFirmwareOriginChooserDialog.CloseViewResult == CloseViewResult.OK)
                    {
                        pathFileName = vmFirmwareOriginChooserDialog.SelectedimagePathFileName;
                    }

                    BindImageFile(pathFileName, isLOrH);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RETIAMMValueInfo<string> FirmwareLImageFileName { get; set; }

        public RETIAMMValueInfo<string> FirmwareLImagePathFileName { get; set; }

        public DeviceValueInfo<string> FirmwareVersionL { get; set; }

        public RETIAMMValueInfo<string> FirmwareHImageFileName { get; set; }

        public RETIAMMValueInfo<string> FirmwareHImagePathFileName { get; set; }

        public DeviceValueInfo<string> FirmwareVersionH { get; set; }

        public override void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
            e.IsSkipIdentification = true;
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();

            IDeviceValues values = Activity.ValuesForWriting;
            IDevice device = WorkOrder.Device;

            if (!FirmwareLImageFileName.Value.IsNullOrWhiteSpace())
                values.FirmwareLImageInfo.SetValue(MiniDLFirmwareImageInfo.FromFile(FirmwareLImagePathFileName.Value));
            else
                values.FirmwareLImageInfo.SetValue(null);

            if (!FirmwareHImageFileName.Value.IsNullOrWhiteSpace())
                values.FirmwareHImageInfo.SetValue(MiniDLFirmwareImageInfo.FromFile(FirmwareHImagePathFileName.Value));
            else
                values.FirmwareHImageInfo.SetValue(null);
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

        public RelayCommand FirmwareLImagePickerCommand { get; protected set; }
        public RelayCommand FirmwareHImagePickerCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            FirmwareLImagePickerCommand = new RelayCommand(() => AskUserForImageFile(false));
            FirmwareHImagePickerCommand = new RelayCommand(() => AskUserForImageFile(true));
        }
    }
}