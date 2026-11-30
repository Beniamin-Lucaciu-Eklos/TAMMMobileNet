using RETIAMM.BL.Import;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using RETIAMM.Common.Extensions;
using RETIAMM.CustomUI;
using RETIAMM.BL.Security;
using RETIAMM.Common;
using RETIAMM.Contracts.Security;
using RETIAMM.Helpers;

namespace RETIAMM.Commands
{
    public class DeviceKeysImportFromFileCommand : RelayCommand<object, object, IDeviceKeys>
    {
        private RETIAMMViewModelBase _viewModel;
        public DeviceKeysImportFromFileCommand(RETIAMMViewModelBase viewModel, Func<bool> fCanExecute)
            : base(fCanExecute)
        {
            _viewModel = viewModel;
        }

        protected override IDeviceKeys OnExecute(object parameter)
        {
            try
            {
                string xmlPathFileName = _viewModel.BrowseForXmlFile();

                if (!xmlPathFileName.IsNullOrEmpty())
                {
                    DeviceKeysXmlImporter importer = XmlImporterFactory.CreateDeviceKeysXmlImporter(xmlPathFileName);
                    importer.DoIt();
                    MessageBoxEx.ShowInformation(ResourcesHelper.FindResourceString("DeviceKeysAcquired"));
                    return importer.Keys;
                }

                return null;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
                return null;
            }
        }
    }
}
