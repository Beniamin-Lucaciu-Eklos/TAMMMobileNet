using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;
using DBEnum;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Views;

namespace RETIAMM.CustomUI.OpenFileDialog
{
    public class OpenDialogViewModel : RETIAMMViewModelBase
    {
        private DirectoryViewModel _currentDirectory;

        private OpenDialogViewModel(RETIAMMViewModelBase parent, bool isSaveDialog)
            : base(parent, null, validateAfterUILoaded: false)
        {
            IsSaveDialog = isSaveDialog;
            Initialize();
            Bind();
            CreateCommands();
            AcceptChanges();
        }

        public static OpenDialogViewModel Create(RETIAMMViewModelBase vm, bool isSaveDialog, params Contracts.FileTypes[] filters)
        {
            OpenDialogViewModel openFileDialog = OpenDialogViewModel.Create(vm, isSaveDialog, true, filters);
            return openFileDialog;
        }

        public static OpenDialogViewModel Create(RETIAMMViewModelBase vm, bool isSaveDialog, bool restoreDirectory, params Contracts.FileTypes[] filters)
        {
            string lastDirectoryChosen = LastDirectoryPath;

            OpenDialogViewModel openFileDialog = new OpenDialogViewModel(vm, isSaveDialog);

            if (filters != null && filters.Length > 0)
            {
                foreach (Contracts.FileTypes filter in filters)
                {
                    openFileDialog.AddFilter(filter);
                    openFileDialog.SetSelectedFilter(filter);
                }
            }

            if (restoreDirectory)
                openFileDialog.SetCurrentDirectory(lastDirectoryChosen);

            return openFileDialog;
        }

        protected override void Initialize()
        {
            AddressBarPath = new RETIAMMValueInfo<string>(this, "AddressBarPath");
            SetupRoot();
            SetupFilters();
        }

        private void SelectDirectory(DirectoryViewModel vmDirectory)
        {
            _currentDirectory = vmDirectory;
            LastDirectoryPath = !_currentDirectory.With(x => x.FullName).IsNullOrEmpty()
                                ? Path.GetFullPath(_currentDirectory.FullName)
                                : LastDirectoryPath;
            AddressBarPath.SetValue(_currentDirectory.With(x => x.FullName));
            StartFilter();
            OnPropertyChanged(() => CurrentDirectory);
        }

        private void SetupRoot()
        {
            IEnumerable<string> logicalDrives = Environment.GetLogicalDrives();
            List<DirectoryViewModel> directories = new List<DirectoryViewModel>();

            string firstLogicalLetter = Environment.GetLogicalDrives().FirstOrDefault();
            DirectoryViewModel firstLogicalDrive = new DirectoryViewModel(new DirectoryInfo(firstLogicalLetter), this) { IsSelected = true };
            firstLogicalDrive.FolderImage = ResourcesHelper.ImageHardDrive;
            directories.Add(firstLogicalDrive);

            foreach (string logicalDrive in logicalDrives.Skip(1))
            {
                string path = logicalDrive.TrimEnd('\\');
                DirectoryViewModel directory = new DirectoryViewModel(new DirectoryInfo(path), this);
                directory.FolderImage = ResourcesHelper.ImageHardDrive;
                directories.Add(directory);
            }

            RootDirectory = new ObservableCollectionEx<DirectoryViewModel>(directories);
        }

        private void SetupFilters()
        {
            FileFilterExtensions = new KvpStringObservableCollection();
        }

        public void AddFilter(FileTypes fileType)
        {
            string key = DBEnum<FileTypes>.GetDBValue(fileType);
            string value = RETIAMM.Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(fileType, FileTypesTags.FileDialogFilter.ToString());

            KVStringPair filter = new KVStringPair(key, value);
            FileFilterExtensions.Add(filter);
        }

        public void RemoveFilter(FileTypes fileType)
        {
            KVStringPair fileFilterfound = FindFilter(fileType);
            if (fileFilterfound != null)
                FileFilterExtensions.Remove(fileFilterfound);
        }

        private KVStringPair FindFilter(FileTypes fileType)
        {
            string keyFilter = DBEnum<FileTypes>.GetDBValue(fileType);

            KVStringPair foundFilter = FileFilterExtensions.FirstOrDefault(x => x.Key == keyFilter);
            return foundFilter;
        }

        public void SetSelectedFilter(FileTypes fileType)
        {
            KVStringPair foundFilter = FindFilter(fileType);
            if (foundFilter != null)
                SelectedFileFilterExtension = foundFilter;
        }

        public void PopulateWithAllFilters()
        {
            List<KVStringPair> filters = new List<KVStringPair>();

            foreach (FileTypes fileType in DBEnum<FileTypes>.GetConstants())
            {
                string key = DBEnum<FileTypes>.GetDBValue(fileType);
                string value = RETIAMM.Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(fileType, FileTypesTags.FileDialogFilter.ToString());

                KVStringPair filter = new KVStringPair(key, value);
                filters.Add(filter);
            }

            FileFilterExtensions.ClearAndAddRange(filters);
        }

        protected override void Bind()
        {
            base.Bind();

            SelectedFileFilterExtension = FileFilterExtensions.FirstOrDefault();

            HeaderIcon = ResourcesHelper.ImageFolderExplorer;

            Validate();
        }

        public void OnCurrentDirectoryChanged(DirectoryViewModel directoryViewModel)
        {
            CurrentDirectory = directoryViewModel;
            string filePath = CurrentDirectory.With(x => x.FullName);

            SetSelectedFilePath(filePath);

            HasFileViewItemSelected = false;
        }

        private void SetSelectedFilePath(string filePath)
        {
            SelectedFilePath = filePath;
        }

        public void OnCurrentFileChanged(FileViewModel fileViewModel)
        {
            string filePath = fileViewModel.With(x => x.FullPath);
            SetSelectedFilePath(filePath);
            HasFileViewItemSelected = true;
        }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            OpenSaveCommand = new RelayCommand(() => OpenOrSave());
            CancelCommand = new RelayCommand(() => Cancel());
            SetCurrentDirectoryCommand = new RelayCommand(() => SetCurrentDirectory(AddressBarPath.Value));
        }

        private bool _isSaveDialog;
        public bool IsSaveDialog
        {
            get { return _isSaveDialog; }
            set
            {
                _isSaveDialog = value;
                HeaderTitle = _isSaveDialog ? ResourcesHelper.FindResourceString("Save") : ResourcesHelper.FindResourceString("FileSelection");
                OpenVisibility = !_isSaveDialog;
                SaveVisibility = _isSaveDialog;
                OnPropertyChanged(() => IsSaveDialog);
            }
        }

        private bool _showOnlyDirectories;
        public bool ShowOnlyDirectories
        {
            get { return _showOnlyDirectories; }
            set { _showOnlyDirectories = value; OnPropertyChanged(() => ShowOnlyDirectories); }
        }

        private bool _openVisibility;
        public bool OpenVisibility
        {
            get
            {
                return _openVisibility;
            }
            set
            {
                _openVisibility = value;
                OnPropertyChanged(() => OpenVisibility);
            }
        }

        private bool _saveVisibility;
        public bool SaveVisibility
        {
            get
            {
                return _saveVisibility;
            }
            set
            {
                _saveVisibility = value;
                OnPropertyChanged(() => SaveVisibility);
            }
        }

        public static string LastDirectoryPath { get; private set; }

        public ObservableCollectionEx<DirectoryViewModel> RootDirectory { get; private set; }

        public DirectoryViewModel CurrentDirectory
        {
            get { return _currentDirectory; }
            set
            {
                if (_currentDirectory != value)
                    SelectDirectory(value);
            }
        }

        private string _selectedFilePath;
        public string SelectedFilePath
        {
            get { return _selectedFilePath; }
            set { _selectedFilePath = value; OnPropertyChanged(() => SelectedFilePath); }
        }

        public bool HasFileViewItemSelected { get; protected set; }

        private KvpStringObservableCollection _fileFilterExtensions;
        public KvpStringObservableCollection FileFilterExtensions
        {
            get
            {
                return _fileFilterExtensions;
            }
            set
            {
                _fileFilterExtensions = value;
                OnPropertyChanged(() => FileFilterExtensions);
            }
        }

        private KVStringPair _selectedFileFilterExtension;
        public KVStringPair SelectedFileFilterExtension
        {
            get
            {
                return _selectedFileFilterExtension;
            }
            set
            {
                _selectedFileFilterExtension = value;
                OnPropertyChanged(() => SelectedFileFilterExtension);

                StartFilter();
            }
        }

        private void StartFilter()
        {
            string filterByFileType = SelectedFileFilterExtension.With(x => x.Key).CleanString();
            if (CurrentDirectory != null)
            {
                CurrentDirectory.FilesCollectionView.Filter = fileviewModel => ApplyFilter(fileviewModel, filterByFileType);
                CurrentDirectory.FilesCollectionView.Refresh();
            }
        }

        private bool ApplyFilter(object fileViewModel, string fileType)
        {
            FileViewModel fileView = fileViewModel as FileViewModel;
            string extension = fileView.With(x => x.Extension);

            return extension.ToLower().Contains(fileType.ToLower());
        }

        public RelayCommand OpenSaveCommand { get; protected set; }

        public RelayCommand CancelCommand { get; protected set; }

        public RelayCommand SetCurrentDirectoryCommand { get; protected set; }

        private void OpenOrSave()
        {
            if (HasFileViewItemSelected || IsSaveDialog)
                RaiseCloseRequest(CloseViewResult.OK);
        }

        private void Cancel()
        {
            HasFileViewItemSelected = false;
            SelectedFilePath = null;
            CurrentDirectory.With(x => x.IsSelected = false);
            RaiseCloseRequest(CloseViewResult.Cancel);
        }

        public RETIAMMValueInfo<string> AddressBarPath { get; protected set; }

        private DirectoryViewModel RecursiveFindByFullPathName(DirectoryViewModel node, string fullPathName)
        {
            if (node == null)
                return null;

            if (node.With(x => x.FullName) == fullPathName)
                return node;

            string inputFullPathName = fullPathName.ToLower();
            string currentNodeFullPathName = node.With(x => x.FullName).ToLower();

            if (inputFullPathName.Contains(currentNodeFullPathName))
            {
                node.Expand();

                foreach (DirectoryViewModel child in node.Subdirectories)
                {
                    DirectoryViewModel found = RecursiveFindByFullPathName(child, fullPathName);
                    if (found != null)
                        return found;
                }
            }

            return null;
        }

        public void SetCurrentDirectory(string addressBarFullPath)
        {
            try
            {
                if (!addressBarFullPath.IsNullOrWhiteSpace())
                {
                    bool isAddresBarPathClean = Path.IsPathRooted(addressBarFullPath);

                    string searchDirectoryPath = isAddresBarPathClean ? addressBarFullPath : addressBarFullPath.TrimEnd(Path.DirectorySeparatorChar);

                    bool existsDirectoryPath = Directory.Exists(searchDirectoryPath);

                    if (existsDirectoryPath)
                        ProcessSearchDirectoryPath(searchDirectoryPath);
                }

            }
            catch (Exception ex)
            {
                MessageBoxEx.ShowError(ex);
            }
        }

        private void ProcessSearchDirectoryPath(string searchDirectoryPath)
        {
            string drivePath = Path.GetPathRoot(searchDirectoryPath);

            DirectoryViewModel firstLetterLogicalDriveRootPath = RootDirectory.FirstOrDefault(x => x.Name.ToLower().Contains(drivePath.ToLower()));
            firstLetterLogicalDriveRootPath.Expand();

            DirectoryViewModel foundCurrentDirectory = RecursiveFindByFullPathName(firstLetterLogicalDriveRootPath, searchDirectoryPath);

            if (foundCurrentDirectory != null)
            {
                foundCurrentDirectory.Expand();
                CurrentDirectory = foundCurrentDirectory;
            }
        }
    }
}