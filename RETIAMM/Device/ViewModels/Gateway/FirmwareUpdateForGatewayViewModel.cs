using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Menu;
using DBEnum;
using RETIAMM.MVVM.Views;
using RETIAMM.Common.Events;
using System.IO;
using RETIAMM.BL.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Device.Firmware;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Helpers;

namespace RETIAMM.Device.ViewModels.Gateway
{
    public class FirmwareUpdateForGatewayViewModel : DeviceActivityWriteBaseViewModel
    {
        private const int KDLMaxLength = 32;
        private const int HasTagMaxLength = 16;
        private const int KeyCMaxLength = 32;

        public FirmwareUpdateForGatewayViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.FirmwareUpdate, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            this.SelectedOperation = new RETIAMMValueInfo<KVStringPair>(this, "SelectedOperation");
            this.SelectedModality = new RETIAMMValueInfo<KVStringPair>(this, "SelectedModality");
            this.SelectedModality.ValueChanged += new EventHandler<EventArgs>(SelectedModality_ValueChanged).MakeWeak(eh => SelectedModality.ValueChanged -= eh);
            this.IsManagementSelectedModality = new RETIAMMValueInfo<bool>(this, "IsManagementSelectedModality");
            this.IsManagementSelectedModality.SetValue(true);
            this.IsInstallerMaintainerSelectedModality = new RETIAMMValueInfo<bool>(this, "IsInstallerMaintainerSelectedModality");
            this.IsInstallerMaintainerSelectedModality.SetValue(false);
            this.IsKDLEnabled = new RETIAMMValueInfo<bool>(this, "IsKDLEnabled");
            this.IsKDLEnabled.SetValue(true);
            this.IsUpgradeModalityEnabled = new RETIAMMValueInfo<bool>(this, "IsUpgradeModalityEnabled");
            this.IsUpgradeModalityEnabled.SetValue(false);
            this.ImageFileName = new RETIAMMValueInfo<string>(this, "ImageFileName");
            this.FirmwareVersion = new RETIAMMValueInfo<string>(this, "FirmwareVersion");
            this.KDL = new RETIAMMValueInfo<string>(this, "KDL");
            this.KDL.MaxLength = KDLMaxLength;
            this.HashTag = new RETIAMMValueInfo<string>(this, "HashTag");
            this.HashTag.MaxLength = HasTagMaxLength;
            this.KeyC = new RETIAMMValueInfo<string>(this, "KeyC");
            this.KeyC.MaxLength = KeyCMaxLength;

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            List<DeviceAssociationType> association = DeviceAssociationType.Management.ToListEx();
            this.Modalities = ObservableCollectionsHelper.UIDeviceAssociationTypes(association);
            Func<FirmwareOperations, string> getFirmwareOperationLocalizedDescription = firmwareOption =>
                                        Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription<FirmwareOperations>(firmwareOption);
            IEnumerable<KVStringPair> operations = DBEnum<FirmwareOperations>.GetConstants().Select(x => new KVStringPair(x.ToString(), getFirmwareOperationLocalizedDescription(x)));
            Operations = new KvpStringObservableCollection(operations);
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForSelectedOperation(SelectedOperation);

            this.AddValidationForSelectedModality(SelectedModality);

            this.AddValidationForImageFileName(ImageFileName);

            this.AddValidationForKDL(KDL, KDLMaxLength);

            this.AddValidationForHashTag(HashTag, HasTagMaxLength);

            this.AddValidationForKeyC(KeyC, KeyCMaxLength);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            this.ImageFileName.SetValue(activityDB.FileName.Value);
            this.FirmwareVersion.SetValue(activityDB.VF);
            this.ImagePathFileName = activityDB.FileName.Value;

            KVStringPair modality = Modalities.FirstOrDefault(x => x.Key == DBEnum<DeviceAssociationType>.GetDBValue(DeviceAssociationType.Management));
            this.SelectedModality.SetValue(modality);
            this.KDL.SetValue(activityDB.FirmwareKDL.Value);
            this.HashTag.SetValue(activityDB.FirmwareHashTag.Value);
            this.KeyC.SetValue(this.WorkOrder.Device.Keys.KEYC);
            BindImageFile(null);

            SelectedOperation.SetValue(this.Operations.First(x => x.Key == FirmwareOperations.FullUpgrade.ToString()));

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        protected override void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
            base.OnImportConfiguration(organizer, activityDB);

            if (activityDB.FileName.IsValid)
            {
                ImageFileName.SetValue(activityDB.FileName.Value);
                ImagePathFileName = activityDB.FileName.Value;
            }

            if (activityDB.FirmwareKDL.IsValid)
                KDL.SetValue(activityDB.FirmwareKDL.Value);

            if (activityDB.FirmwareHashTag.IsValid)
                HashTag.SetValue(activityDB.FirmwareHashTag.Value);

            if (activityDB.KeyC.IsValid)
                KeyC.SetValue(activityDB.KeyC.Value);
        }

        private void BindImageFile(string pathFileName)
        {
            if (!pathFileName.IsNullOrEmpty())
            {
                this.ImagePathFileName = pathFileName;
                this.ImageFileName.SetValue(Path.GetFileName(pathFileName));

                FirmwareVersion fv = FirmwareVersionDB.SearchFor<FirmwareVersion>(App.UserContext.IDN, null, null, null, null, ImageFileName.Value).FirstOrDefault();
                if (fv != null)
                {
                    this.FirmwareVersion.SetValue(fv.VF);
                    fv.ImagePathFileName = pathFileName;
                    if (!fv.FID.IsNullOrEmpty() && fv.FID.Length == 48)
                    {
                        this.KDL.SetValue(fv.FID.Substring(0, 32));
                        this.HashTag.SetValue(fv.FID.Substring(32));
                    }
                }
                else
                {
                    this.FirmwareVersion.SetValue(ResourcesHelper.FindResourceString("UnknownVersion"));
                }

            }
            else
            {
                this.FirmwareVersion.SetValue(null);
            }

        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();
        }

        private void AskUserForImageFile()
        {
            try
            {
                CloseViewResult closeResult;

                using (FirmwareOriginChooserDialogViewModel vmFirmwareOriginChooserDialogViewModel = new FirmwareOriginChooserDialogViewModel(null, null, this.WorkOrder))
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

        public RETIAMMValueInfo<KVStringPair> SelectedOperation { get; protected set; }
        public KvpStringObservableCollection Operations { get; protected set; }

        public RETIAMMValueInfo<String> ImageFileName { get; set; }
        public string ImagePathFileName { get; set; }

        public RETIAMMValueInfo<string> FirmwareVersion { get; set; }

        public KvpStringObservableCollection Modalities { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> SelectedModality { get; protected set; }

        private void SelectedModality_ValueChanged(object sender, EventArgs e)
        {
            try
            {
                if (!MaskedChanges)
                {
                    using (MaskChanges())
                    {
                        this.Validate(KDL.PropertyName, KDL);
                        this.Validate(HashTag.PropertyName, HashTag);
                        this.Validate(KeyC.PropertyName, KeyC);
                    }
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RETIAMMValueInfo<bool> IsManagementSelectedModality { get; protected set; }

        public RETIAMMValueInfo<bool> IsInstallerMaintainerSelectedModality { get; protected set; }

        public RETIAMMValueInfo<bool> IsKDLEnabled { get; protected set; }

        public RETIAMMValueInfo<bool> IsUpgradeModalityEnabled { get; protected set; }

        public RETIAMMValueInfo<String> KDL { get; set; }

        public RETIAMMValueInfo<String> HashTag { get; set; }

        public RETIAMMValueInfo<string> KeyC { get; set; }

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
            values.FirmwareUpdateModality.SetValue(DBEnum<DeviceAssociationType>.ParseDBValue(this.SelectedModality.Value.Key));
            values.FirmwareImagePathFileName.SetValue(this.ImagePathFileName);
            values.FirmwareOperation.SetValue((FirmwareOperations)Enum.Parse(typeof(FirmwareOperations), this.SelectedOperation.Value.Key));

            byte[] kdl = this.KDL.Value.HexStringToByteArray();
            byte[] hashTag = this.HashTag.Value.HexStringToByteArray();
            values.FirmwareImageKDL.SetValue(kdl);
            values.FirmwareImageHashTag.SetValue(hashTag);

            values.FirmwareKeyC.SetValue(this.KeyC.Value.HexStringToByteArray());
        }

        public override void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest)
        {
            AppDispatcher.Invoke(new Action(() =>
           {
               string message = ResourcesHelper.FindResourceString("MessageFirmwareActivateConfirm");
               using (FirmwareActivateConfirmationViewModel vmConfirmation = new FirmwareActivateConfirmationViewModel(this, "FirmwareActivateConfirmation", message))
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

        public RelayCommand ImagePickerCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ImagePickerCommand = new RelayCommand(() => AskUserForImageFile());
        }
    }
}