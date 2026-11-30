using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.Common.Events;
using RETIAMM.Common;
using RETIAMM.BL.Import;
using RETIAMM.CustomUI;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Events;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Helpers;

namespace RETIAMM.Device
{
    public class ConfigurationImportFileSelectorViewModel : RETIAMMViewModelBase
    {
        public WeakActionEvent<string> ImportConfiguration { get; set; }

        public ConfigurationImportFileSelectorViewModel()
            : this(null, null, null)
        {
        }

        public ConfigurationImportFileSelectorViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            ImportConfiguration = new WeakActionEvent<string>();
            WorkOrder = workOrder;
            Bind();
            CreateCommands();
            EnsureMenuItems();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            //nothing to do here
        }

        protected override void Bind()
        {
            base.Bind();

            if (WorkOrder != null)
            {
                string pathFileName = new ConfigurationImportFolderManager().GetPredefinedFileName(WorkOrder.Organizer.IDN, WorkOrder.Device.Model.Name);
                XmlFileName = System.IO.Path.GetFileNameWithoutExtension(pathFileName);
            }
            else
            {
                XmlFileName = null;
            }

            Validate();
        }

        private BLWorkOrder _workOrder;
        public BLWorkOrder WorkOrder
        {
            get { return _workOrder; }
            set
            {
                _workOrder = value;
                Bind();
            }
        }

        private string _xmlFileName;
        public string XmlFileName
        {
            get
            {
                return _xmlFileName;
            }
            set
            {
                _xmlFileName = value;
                OnPropertyChanged(() => XmlFileName);
            }
        }

        public bool CanLoadConfigurationFromFile { get { return !XmlFileName.IsNullOrWhiteSpace(); } }

        private void LoadConfigurationFromFile()
        {
            try
            {
                string pathFileName = new ConfigurationImportFolderManager().GetPredefinedFileName(WorkOrder.Organizer.IDN, WorkOrder.Device.Model.Name);
                OnImportConfiguration(pathFileName);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private void AcquireFile()
        {
            try
            {
                string xmlPathFileName = this.BrowseForXmlFile();
                if (!xmlPathFileName.IsNullOrEmpty())
                {
                    new ConfigurationImportFolderManager().AcquireFile(WorkOrder.Organizer.IDN, WorkOrder.Device.Model.Name, xmlPathFileName);
                    Bind();
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        protected virtual void OnImportConfiguration(string xmlPathFileName)
        {
            WeakActionEvent<string> handler = ImportConfiguration;
            if (handler != null)
                handler.Invoke(xmlPathFileName);
        }

        public RelayCommand LoadConfigurationFromFileCommand { get; private set; }

        public RelayCommand AcquireFileCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            LoadConfigurationFromFileCommand = new RelayCommand(() => LoadConfigurationFromFile(),
                                                                            () => CanLoadConfigurationFromFile);

            AcquireFileCommand = new RelayCommand(() => AcquireFile());
        }
    }
}