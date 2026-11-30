using RETIAMM.BL.IO;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Media;

namespace RETIAMM.CustomUI.OpenFileDialog
{
    public class FileViewModel : ValueInfoNotifierBase
    {
        private readonly FileInfo _data;

        public string Name
        {
            get { return _data.Name; }
        }

        public string FullPath
        {
            get { return _data.FullName; }
        }

        public long Size
        {
            get { return _data.Length; }
        }

        public string Extension
        {
            get { return _data != null ? _data.Extension.CleanString() : string.Empty; }
        }

        public FileViewModel(FileInfo fi)
            : base(null)
        {
            _data = fi;

            Initialize();
        }

        private void Initialize()
        {
            try
            {
                FileImage = Win32FileInterop.LoadIcon(FullPath);
            }
            catch (Exception)
            {
            }
        }

        private ImageSource _fileImage;
        public ImageSource FileImage
        {
            get { return _fileImage; }
            set { _fileImage = value; OnPropertyChanged(() => FileImage); }
        }
    }
}
