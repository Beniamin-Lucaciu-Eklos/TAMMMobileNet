using RETIAMM.Common.Events;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.MVVM.Menu;
using System.Windows;
using RETIAMM.BL.Synchronization;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;

namespace RETIAMM.Commands
{
    public class SynchronizeWithServerCommand : RelayCommand<object, object, ITaskResult<WebServiceOutcome>>
    {
        private bool _withUIResults;

        public SynchronizeWithServerCommand(bool withUIResults, Func<bool> fCanExecute)
            : this(withUIResults, null, fCanExecute)
        {
        }

        public SynchronizeWithServerCommand(bool withUIResults, Action<ITaskResult<WebServiceOutcome>> completed, Func<bool> fCanExecute)
            : base(fCanExecute)
        {
            _withUIResults = withUIResults;
            if (completed != null)
                CommandCompleted += completed;
        }

        protected override ITaskResult<WebServiceOutcome> OnExecute(object parameter)
        {
            try
            {
                ITaskResult<WebServiceOutcome> result;

                using (IAMMServiceProxy svcAMM = App.CreateAMMService())
                {
                    SynchronizeWithRETIAMMServerTask tSync = new SynchronizeWithRETIAMMServerTask(svcAMM, App.Settings);
                    result = ProgressDialog.Execute(ResourcesHelper.FindResourceString("Synchronization"), tSync);
                }

                if (_withUIResults)
                    ShowUIResults(result);

                return result;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
                return new TaskResult<WebServiceOutcome>(new WebServiceOutcome(DataOutcomes.OtherErrors, ex), false, ex);
            }
        }

        private void ShowUIResults(ITaskResult<WebServiceOutcome> result)
        {
            if (result.Outcome.Outcome == DataOutcomes.Success)
            {
                MessageBoxEx.ShowInformation(ResourcesHelper.FindResourceString("SynchronizationComplete"));
            }
            else if (!(result.Exception is TaskCanceledException))
            {
                MessageBoxEx.ShowError(result.Exception.Message);
            }
        }
    }

    public class SynchronizeWithServerMenuItem : MenuItemViewModel
    {
        public SynchronizeWithServerMenuItem(bool withUIResults, Action<ITaskResult<WebServiceOutcome>> completed, Func<bool> fCanExecute)
            : base(null, null, null, null, null)
        {
            MenuTitle = ResourcesHelper.FindResourceString("SynchronizeWithServer");
            MenuGlyphText = new GlyphText(null, "\uf015", ResourcesHelper.FindResourceAs<Style>("FontAwesome"));
            Command = new SynchronizeWithServerCommand(withUIResults, completed, fCanExecute);
        }

        public new SynchronizeWithServerCommand Command
        {
            get { return base.Command as SynchronizeWithServerCommand; }
            set { base.Command = value; }
        }
    }
}
