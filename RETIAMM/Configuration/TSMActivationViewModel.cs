using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using System.Text.RegularExpressions;
using System.Collections.ObjectModel;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Helpers;
using RETIAMM.Commands;
using RETIAMM.CustomUI;
using RETIAMM.BL.Services;
using RETIAMM.Common;
using RETIAMM.Common.Events;
using RETIAMM.Common.IValue;
using RETIAMM.MVVM.Views;

namespace RETIAMM.Configuration
{
    public class TSMActivationViewModel : RETIAMMViewModelBase
    {
        public TSMActivationViewModel()
            : this(null, null)
        {
        }

        public TSMActivationViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Bind();
            CreateCommands();
            EnsureMenuItems();
        }

        protected override void Initialize()
        {
            ActivationKey = new RETIAMMValueInfo<string>(this, "ActivationKey");
            ActivationKey.ValueChanged += new EventHandler<EventArgs>(ActivationKey_ValueChanged).MakeWeak(eh => ActivationKey.ValueChanged -= eh);
            ActivationKey.MaxLength = RETIAMM.Comm.Helpers.TSMActivationHelper.ActivationKeyMaxLength;
        }

        private void ActivationKey_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                OnPropertyChanged(() => ActivateTSMLibraryCommand);
            }
        }

        public RETIAMMValueInfo<string> ActivationKey { get; protected set; }

        private void ActivateTSMLibrary()
        {
            try
            {
                TSMActivationHelper.Activate(ActivationKey.Value);

                if (TSMActivationHelper.IsTSMActivated())
                    RaiseCloseRequest(CloseViewResult.OK);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public RelayCommand ActivateTSMLibraryCommand { get; private set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ActivateTSMLibraryCommand = new RelayCommand(ActivateTSMLibrary, () => !ActivationKey.Value.IsNullOrWhiteSpace());
        }
    }
}
