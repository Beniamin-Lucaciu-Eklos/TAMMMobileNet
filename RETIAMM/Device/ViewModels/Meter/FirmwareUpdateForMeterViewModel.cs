using DBEnum;
using RETIAMM.BL.Devices;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.Device.Firmware;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Views;
using RETIAMM.WorkOrder;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;

namespace RETIAMM.Device.ViewModels.Meter
{
    public class FirmwareUpdateForMeterViewModel : DeviceActivityWriteBaseViewModel
    {
        private const int KDLMaxLength = 32;
        private const int HasTagMaxLength = 16;
        private const int KeyCMaxLength = 32;

        private List<PreProtectedInfo> _preProtectedMessages;

        public FirmwareUpdateForMeterViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.FirmwareUpdate, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            PreProtectedStatus = new RETIAMMValueInfo<string>(this, "PreProtectedStatus");
            SelectedOperation = new RETIAMMValueInfo<KVStringPair>(this, "SelectedOperation");
            SelectedModality = new RETIAMMValueInfo<KVStringPair>(this, "SelectedModality");
            SelectedModality.ValueChanged += new EventHandler<EventArgs>(SelectedModality_ValueChanged).MakeWeak(eh => SelectedModality.ValueChanged -= eh);
            IsManagementSelectedModality = new RETIAMMValueInfo<bool>(this, "IsManagementSelectedModality");
            IsInstallerMaintainerSelectedModality = new RETIAMMValueInfo<bool>(this, "IsInstallerMaintainerSelectedModality");
            IsKDLEnabled = new RETIAMMValueInfo<bool>(this, "IsKDLEnabled");
            IsUpgradeModalityEnabled = new RETIAMMValueInfo<bool>(this, "IsUpgradeModalityEnabled");
            ImageFileName = new RETIAMMValueInfo<string>(this, "ImageFileName");
            FirmwareVersion = new RETIAMMValueInfo<string>(this, "FirmwareVersion");
            KDL = new RETIAMMValueInfo<string>(this, "KDL");
            KDL.MaxLength = KDLMaxLength;
            HashTag = new RETIAMMValueInfo<string>(this, "HashTag");
            HashTag.MaxLength = HasTagMaxLength;
            KeyC = new RETIAMMValueInfo<string>(this, "KeyC");
            KeyC.MaxLength = KeyCMaxLength;
            _preProtectedMessages = new List<PreProtectedInfo>();

            Operations = new KvpStringObservableCollection();

            LoadDemographicsData();
        }

        private void LoadDemographicsData()
        {
            List<DeviceAssociationType> associationTypes = new List<DeviceAssociationType>();

            if (WorkOrder.Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_IM))
                associationTypes.Add(DeviceAssociationType.InstallerMaintainer);

            if (WorkOrder.Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_MG))
                associationTypes.Add(DeviceAssociationType.Management);

            Modalities = ObservableCollectionsHelper.UIDeviceAssociationTypes(associationTypes);

            IsUpgradeModalityEnabled.SetValue(associationTypes.Count > 1);

            if (WorkOrder.Device.Model.Supports(UIModelParam.FW_UPDATE_TRANSFER_MODE))
            {
                Func<FirmwareOperations, string> getFirmwareOperationLocalizedDescription = firmwareOption =>
                                        Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription<FirmwareOperations>(firmwareOption);

                IEnumerable<KVStringPair> operations = DBEnum<FirmwareOperations>.GetConstants().Select(x => new KVStringPair(x.ToString(), getFirmwareOperationLocalizedDescription(x)));
                Operations = new KvpStringObservableCollection(operations);
            }
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();

            this.AddValidationForSelectedOperation(SelectedOperation, Operations);

            this.AddValidationForSelectedModality(SelectedModality, () => Modalities == null || Modalities.Count == 0);

            this.AddValidationForImageFileName(ImageFileName);

            this.AddValidationForFirmwareVersion(FirmwareVersion, () => WorkOrder);

            this.AddValidationForKDL(KDL, IsManagementSelectedModality, KDLMaxLength);

            this.AddValidationForHashTag(HashTag, IsManagementSelectedModality, HasTagMaxLength);

            this.AddValidationForKeyC(KeyC, IsManagementSelectedModality, KeyCMaxLength);

            this.AddValidationForPreProtectedStatus(PreProtectedStatus, SelectedModality, IsManagementSelectedModality, _preProtectedMessages);
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            PreProtectedStatus.SetValue(null);
            ImageFileName.SetValue(activityDB.FileName.Value);
            FirmwareVersion.SetValue(activityDB.VF);
            ImagePathFileName = activityDB.FileName.Value;

            //TMBL [FW] FirmwareUpdateForMeterViewModel 
            if (!RETIAMMDebug.DEBUG_FILL_FIRMWARE_WITH_DUMMY_DATA)
            {
                KVStringPair installerMaintainerModality = Modalities.FirstOrDefault(x => x.Key == DBEnum<DeviceAssociationType>.GetDBValue(DeviceAssociationType.InstallerMaintainer));

                SelectedModality.SetValue(installerMaintainerModality);

                KDL.SetValue(activityDB.FirmwareKDL.Value);
                HashTag.SetValue(activityDB.FirmwareHashTag.Value);
                KeyC.SetValue(WorkOrder.Device.Keys.KEYC);

                BindImageFile(null);

                BindPreProtected(null);
            }
            else
            {
                BindImageFile(@"C:\Temp\Firmware\FW_APP_PT_V9302_B9_MHW2016_MFT00000208_CHW2360.bin");

                var associationType = DeviceAssociationType.Management;
                KVStringPair mangementModality = Modalities.FirstOrDefault(x => x.Key == DBEnum<DeviceAssociationType>.GetDBValue(associationType));
                SelectedModality.SetValue(mangementModality);

                if (associationType == DeviceAssociationType.Management)
                {
                    KDL.SetValue("4142434445464748494A4B4C4D4E4F50");
                    HashTag.SetValue("3030303030303030");
                    KeyC.SetValue("58E2D30325480185D50F5A3014F2E131");
                }
                else
                {
                    var preProtected = new PreProtectedInfo(new byte[] { }, 1000);
                    BindPreProtected(preProtected.ToListEx());
                }
            }

            if (Operations != null && Operations.Count > 0)
                SelectedOperation.SetValue(Operations.First(x => x.Key == FirmwareOperations.FullUpgrade.ToString()));

            FillMissingBOValuesWithDeviceValues();

            Validate();
        }

        private void BindImageFile(string pathFileName)
        {
            if (!pathFileName.IsNullOrEmpty())
            {
                ImagePathFileName = pathFileName;
                ImageFileName.SetValue(Path.GetFileName(pathFileName));

                FirmwareVersion fv = FirmwareVersionDB.SearchFor<FirmwareVersion>(App.UserContext.IDN, WorkOrder.Device.Model.Name, null, null, null, ImageFileName.Value).FirstOrDefault();
                if (fv != null)
                {
                    FirmwareVersion.SetValue(fv.VF);
                    fv.ImagePathFileName = pathFileName;
                    if (!fv.FID.IsNullOrEmpty() && fv.FID.Length == 48)
                    {
                        KDL.SetValue(fv.FID.Substring(0, 32));
                        HashTag.SetValue(fv.FID.Substring(32));
                    }
                }
                else
                {
                    FirmwareVersion.SetValue(ResourcesHelper.FindResourceString("UnknownVersion"));
                }

                if (WorkOrder.Device.Model.Supports(SequenceModelParam.SEQUENCE_UPDATE_FIRMWARE_SAMGAS_GSM_DLMS_UNITS))
                {
                    KDL.SetValue(ComputeImageKdl(ImagePathFileName).ToHexString());
                    HashTag.SetValue(ComputeImageHashTag().ToHexString());
                }
            }
            else
            {
                FirmwareVersion.SetValue(null);
            }
        }

        private void BindPreProtected(List<PreProtectedInfo> messages)
        {
            int messagesCount = messages != null ? messages.Count : 0;
            _preProtectedMessages.Clear();
            if (messagesCount > 0)
                _preProtectedMessages.AddRange(messages);
            string preProtectedStatusMaskFormat = ResourcesHelper.FindResourceString("AcquireMessagesMask");
            string preProtectedStatusDescription = string.Format(preProtectedStatusMaskFormat, messagesCount);
            PreProtectedStatus.SetValue(preProtectedStatusDescription);
        }

        protected override void FillMissingBOValuesWithDeviceValues()
        {
            base.FillMissingBOValuesWithDeviceValues();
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

        private void ManageDonwloadedPreProtected(List<PreProtectedInfo> messages)
        {
            try
            {
                BindPreProtected(messages);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ManageDownloadedKeys(MDMSecurityKeys securityKeys)
        {
            try
            {
                KeyC.SetValue(securityKeys.Keys.KEYC);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RETIAMMValueInfo<string> PreProtectedStatus { get; protected set; }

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
                IsManagementSelectedModality.SetValue(SelectedModality.Value != null && SelectedModality.Value.Key == (DBEnum<DeviceAssociationType>.GetDBValue(DeviceAssociationType.Management)));
                IsInstallerMaintainerSelectedModality.SetValue(SelectedModality.Value != null && SelectedModality.Value.Key == (DBEnum<DeviceAssociationType>.GetDBValue(DeviceAssociationType.InstallerMaintainer)));
                IsKDLEnabled.SetValue(WorkOrder.Device.Model.Supports(UIModelParam.FW_UPDATE_UNITS_MG));

                if (!MaskedChanges)
                {
                    using (MaskChanges())
                    {
                        Validate(PreProtectedStatus.PropertyName, PreProtectedStatus);
                        Validate(KDL.PropertyName, KDL);
                        Validate(HashTag.PropertyName, HashTag);
                        Validate(KeyC.PropertyName, KeyC);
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

            if (SelectedModality != null && SelectedModality.Value != null)
                values.FirmwareUpdateModality.SetValue(DBEnum<DeviceAssociationType>.ParseDBValue(SelectedModality.Value.Key));

            values.FirmwareInitiatePreProtectedMessages.SetValue(_preProtectedMessages);

            values.FirmwareImagePathFileName.SetValue(ImagePathFileName);

            if (SelectedOperation != null && SelectedOperation.Value != null)
                values.FirmwareOperation.SetValue((FirmwareOperations)Enum.Parse(typeof(FirmwareOperations), SelectedOperation.Value.Key));

            values.FirmwareVersion.SetValue(FirmwareVersion.Value);

            if (KDL != null)
            {
                byte[] kdl = KDL.Value.HexStringToByteArray();
                values.FirmwareImageKDL.SetValue(kdl);
            }

            if (HashTag != null)
            {
                byte[] hashTag = HashTag.Value.HexStringToByteArray();
                values.FirmwareImageHashTag.SetValue(hashTag);
            }

            if (KeyC != null)
                values.FirmwareKeyC.SetValue(KeyC.Value.HexStringToByteArray());
        }

        private byte[] ComputeImageHashTag()
        {
            byte[] hashtag = { 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30, 0x30 };
            return hashtag;
        }

        private byte[] ComputeImageKdl(string imagePathFileName)
        {
            byte[] kdl;
            byte[] src = File.ReadAllBytes(imagePathFileName);
            using (HashAlgorithm md5 = HashAlgorithm.Create("MD5"))
            {
                md5.TransformFinalBlock(src, 0, src.Length);
                kdl = md5.Hash;
            }
            return kdl;
        }

        private byte[] ComputeImageIdentifier(byte[] kdl, byte[] hashtag)
        {
            byte[] identifier = new byte[kdl.Length + hashtag.Length + 5];

            using (MemoryStream ms = new MemoryStream(identifier))
            {
                ms.Write(kdl, 0, kdl.Length);
                ms.Write(hashtag, 0, hashtag.Length);
                ms.Write(new byte[] { 0x07, 0xDF, 0x01, 0x01, 0xFF }, 0, 5);
            }

            return identifier;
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

        public DevicePreProtectedDownloadFromServerCommand DownloadPreProtectedCommand { get; protected set; }
        public DeviceKeysDownloadFromServerCommand DownloadKeyCCommand { get; protected set; }
        public RelayCommand ImagePickerCommand { get; protected set; }

        private bool IsDownloadPreProtectedEnabled()
        {
            return !(IsInstallerMaintainerSelectedModality.Value && ImageFileName.Value.IsNullOrWhiteSpace());
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ImagePickerCommand = new RelayCommand(() => AskUserForImageFile());

            DownloadPreProtectedCommand = new DevicePreProtectedDownloadFromServerCommand(() => WorkOrder.Device,
                                                                                          () => ImageFileName.Value,
                                                                                          () => IsDownloadPreProtectedEnabled());

            DownloadPreProtectedCommand.CommandCompleted += ManageDonwloadedPreProtected;

            DownloadKeyCCommand = new DeviceKeysDownloadFromServerCommand(() => WorkOrder.Device,
                                                                          () => App.CreateAMMService(),
                                                                          () => false,
                                                                          () => true);

            DownloadKeyCCommand.CommandCompleted += k => ManageDownloadedKeys(k);
        }
    }
}