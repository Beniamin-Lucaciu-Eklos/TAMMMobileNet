using RETIAMM.Helpers;
using RETIAMM.Extensions;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Linq;
using System.Windows;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.WorkOrder;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Menu;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Contracts.Apm;
using RETIAMM.BL.Import;
using RETIAMM.Commands;

namespace RETIAMM.Device.ViewModels
{
    public abstract class DeviceActivityWriteBaseViewModel : DeviceActivityBaseViewModel, IDeviceActivityPerformer
    {
        public DeviceActivityWriteBaseViewModel(WorkOrderPerformViewModel parent, DeviceActivityCauses? activityCause, bool validateAfterUILoaded)
            : base(parent, activityCause, validateAfterUILoaded)
        {
            Initialize();
            SetupValidations();
            Bind();
            CreateCommands();
            EnsureMenuItems();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            ConfigurationImportFileViewModel = new ConfigurationImportFileSelectorViewModel(null, null, WorkOrder);
            ConfigurationImportFileViewModel.ImportConfiguration += file => ImportConfiguration(file);
        }

        protected virtual void SetupValidations()
        {
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            ConfigurationImportFileViewModel.WorkOrder = WorkOrder;
        }

        protected virtual void FillMissingBOValuesWithDeviceValues()
        {
        }

        public virtual void ReconciliateOrganizer()
        {
        }

        protected virtual void OnImportConfiguration(Organizer organizer, IOrganizerRows activityDB)
        {
        }

        public virtual IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public virtual void OnSetupActivityForWriting()
        {
        }

        public virtual bool InterestedToPartialResults()
        {
            return false;
        }

        public virtual void OnBeforeExecute(IDeviceActivityPerformEventArgs e)
        {
        }

        private void ProgressRequestConfirmation(object sender, TaskProgressRequestConfirmationEventArgs e)
        {
            OnProgressRequestConfirmation(e);
        }

        public virtual void OnProgressRequestConfirmation(TaskProgressRequestConfirmationEventArgs eProgressRequest)
        {
            eProgressRequest.CanContinue = true;
        }

        public virtual void OnExecutionResult(IDeviceActivityPerformEventArgs e)
        {
        }

        public virtual void ReconciliateSequenceResult(SequenceModelParam sequenceID)
        {
            Activity.ReconciliateSequenceResult(sequenceID);
        }

        public virtual void OnAfterExecute()
        {
        }

        IWorkOrder IDeviceActivityPerformer.WorkOrder { get { return WorkOrder; } }

        IDeviceActivity IDeviceActivityPerformer.Activity
        {
            get { return Activity; }
        }

        public virtual ProceedResult Proceed(IDeviceActivityPerformer performer)
        {
            return Parent.Proceed(performer);
        }

        public virtual bool Cancel()
        {
            throw new NotImplementedException();
        }

        private void ImportConfiguration()
        {
            string xmlPathFileName = this.BrowseForXmlFile();
            if (!xmlPathFileName.IsNullOrEmpty())
            {
                ImportConfiguration(xmlPathFileName);
            }
        }

        private void ImportConfiguration(string xmlPathFileName)
        {
            try
            {
                Organizer organizerForImport = new Organizer();
                OrganizerRows activityDBForImport = new OrganizerRows();
                ConfigurationXmlImporter importer = XmlImporterFactory.CreateConfigurationXmlImporter(xmlPathFileName, organizerForImport, activityDBForImport);
                importer.DoIt();
                OnImportConfiguration(organizerForImport, activityDBForImport);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected virtual void ResetConfiguration()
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

        protected virtual bool CanProceed()
        {
            return true;
        }

        public RelayCommand ProceedCommand { get; protected set; }
        private Visibility _proceedVisibility;

        public Visibility ProceedVisibility
        {
            get { return _proceedVisibility; }
            set { _proceedVisibility = value; OnPropertyChanged(() => ProceedVisibility); }
        }

        public ConfigurationImportFileSelectorViewModel ConfigurationImportFileViewModel { get; set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ProceedCommand = new RelayCommand(() =>
            {
                try
                {
                    Proceed(this);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
            , CanProceed);
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupChildMenuItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = base.SetupChildMenuItems();

            ConfigurationResetMenuItem miConfigurationReset = new ConfigurationResetMenuItem(new RelayCommand(() => ResetConfiguration(), () => true));
            childMenuItems.Add(miConfigurationReset);

            return childMenuItems;
        }

        protected override ObservableCollectionEx<MenuItemViewModel> SetupDotsMenuBarItems()
        {
            ObservableCollectionEx<MenuItemViewModel> childMenuItems = base.SetupDotsMenuBarItems();

            childMenuItems.Insert(0, new ConfigurationViewMenuItem(this, () => true));

            return childMenuItems;
        }
    }
}
