using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Commands;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.BL.Synchronization;
using RETIAMM.BL.Import;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Apm;
using RETIAMM.Helpers;
using RETIAMM.BL.Export;

namespace RETIAMM.Commands
{
    public class ReadConfigurationFromFileCommand : RelayCommand<object, object, bool>
    {
        private RETIAMMViewModelBase _viewModel;
        public ReadConfigurationFromFileCommand(RETIAMMViewModelBase viewModel, Func<bool> fCanExecute)
            : base(fCanExecute)
        {
            _viewModel = viewModel;
        }

        protected override bool OnExecute(object parameter)
        {
            try
            {
                string xmlPathFileName = _viewModel.BrowseForXmlFile();
                if (!xmlPathFileName.IsNullOrWhiteSpace())
                {
                    var outcome = new RETIAMMConfigOutcome();
                    _ = outcome;
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
                return false;
            }
        }
    }

    public class ExportConfigurationToFileCommand : RelayCommand<object, object, bool>
    {
        public ExportConfigurationToFileCommand(Func<bool> fCanExecute)
            : base(fCanExecute)
        {
        }

        protected override bool OnExecute(object parameter)
        {
            try
            {
                string xmlPathFileName = GuiHelper.SaveToAnXmlFile();
                return !xmlPathFileName.IsNullOrWhiteSpace();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
                return false;
            }
        }
    }
}
