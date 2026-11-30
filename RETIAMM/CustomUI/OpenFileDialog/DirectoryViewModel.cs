using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace RETIAMM.CustomUI.OpenFileDialog
{
    public class DirectoryViewModel : ValueInfoNotifierBase
    {
        private bool _isSelected, _isExpanded;
        private readonly DirectoryInfo _data;
        private readonly ObservableCollectionEx<FileViewModel> _files;
        private readonly ObservableCollectionEx<DirectoryViewModel> _subdirectories;

        public string Name
        {
            get { return _data.Name; }

            set
            {
                string newValue = value;
                if (!string.IsNullOrEmpty(newValue))
                {
                    string fullName = _data.FullName.TrimEnd(Path.DirectorySeparatorChar);

                    string directoryPath = fullName.Substring(0, fullName.Length - _data.Name.Length);
                    if (!string.IsNullOrEmpty(directoryPath) && directoryPath != fullName)
                    {
                        string newFullName = Path.Combine(directoryPath, newValue);
                        try
                        {
                            _data.MoveTo(newFullName);
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }

                OnPropertyChanged(() => Name);
            }
        }

        public string FullName
        {
            get { return _data.FullName; }
        }

        public bool IsSelected
        {
            get { return _isSelected; }
            set
            {
                if (_isSelected != value)
                {
                    _isSelected = value;

                    if (_isSelected)
                    {

                        _files.Clear();
                        try
                        {
                            IEnumerable<FileInfo> files = _data.GetFiles()
                                .Where(f => (f.Attributes & (FileAttributes.Hidden | FileAttributes.System)) == 0);
                            foreach (FileInfo file in files)
                            {
                                _files.Add(new FileViewModel(file));
                            }

                        }
                        catch
                        {
                            // Ignore file/security exceptions
                        }

                        OnPropertyChanged(() => TotalFiles);
                        OnPropertyChanged(() => TotalFileSize);

                        OpenFileDialogViewModel.OnCurrentDirectoryChanged(this);
                    }
                    else
                    {
                        _files.Clear();
                    }

                    OnPropertyChanged(() => IsSelected);
                }
            }
        }

        public bool IsExpanded
        {
            get { return _isExpanded; }
            set
            {
                if (_isExpanded != value)
                {
                    _isExpanded = value;
                    if (_isExpanded && !MaskedChanges)
                    {
                        _subdirectories.Clear();
                        try
                        {
                            IEnumerable<DirectoryInfo> directories = _data.GetDirectories()
                                .Where(d => (d.Attributes & (FileAttributes.Hidden | FileAttributes.System)) == 0);

                            foreach (DirectoryInfo directory in directories)
                            {
                                _subdirectories.Add(new DirectoryViewModel(directory, OpenFileDialogViewModel));
                            }
                        }
                        catch
                        {
                            // Ignore security/access errors
                        }

                    }

                    else
                    {
                        _subdirectories.Clear();
                    }
                }

                OnPropertyChanged(() => IsExpanded);
            }
        }

        private ICollectionView _filesCollectionView;

        public ICollectionView FilesCollectionView
        {
            get { return _filesCollectionView; }
        }

        public IList<FileViewModel> Files { get { return _files; } }

        private FileViewModel _selectedFile;
        public FileViewModel SelectedFile
        {
            get { return _selectedFile; }
            set
            {
                if (_selectedFile != value)
                {
                    _selectedFile = value;
                    OnPropertyChanged(() => SelectedFile);
                    OpenFileDialogViewModel.OnCurrentFileChanged(value);
                }
            }
        }

        public IList<DirectoryViewModel> Subdirectories { get { return _subdirectories; } }

        public int TotalFiles { get { return _files.Count; } }

        public long TotalFileSize { get { return _files.Sum(file => file.Size); } }

        public OpenDialogViewModel OpenFileDialogViewModel { get; protected set; }

        public DirectoryViewModel(DirectoryInfo di, OpenDialogViewModel openFileDialogViewModel)
            : base(null)
        {
            _data = di;
            _files = new ObservableCollectionEx<FileViewModel> { };
            _subdirectories = new ObservableCollectionEx<DirectoryViewModel> { };
            OpenFileDialogViewModel = openFileDialogViewModel;

            Initialize();
        }

        private void Initialize()
        {
            FolderImage = ResourcesHelper.ImageFolderOpen;
            _filesCollectionView = CollectionViewSource.GetDefaultView(_files);
            _filesCollectionView.CurrentChanged += new EventHandler(filesCollectionView_CurrentChanged);
        }

        private void filesCollectionView_CurrentChanged(object sender, EventArgs e)
        {
            SelectedFile = _filesCollectionView.CurrentItem as FileViewModel;
        }

        private ImageSource _folderImage;
        public ImageSource FolderImage
        {
            get { return _folderImage; }
            set { _folderImage = value; OnPropertyChanged(() => FolderImage); }
        }

        public void Expand()
        {
            IsExpanded = true;
            IsSelected = true;
        }
    }
}