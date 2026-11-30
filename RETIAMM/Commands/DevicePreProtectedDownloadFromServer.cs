using RETIAMM.BL.Helpers;
using RETIAMM.BL.Security;
using RETIAMM.BL.Services;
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
using RETIAMM.Comm.Helpers;
using RETIAMM.BL.Synchronization;
using RETIAMM.BL.Devices;
using RETIAMM.Contracts.Apm;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using RETIAMM.Common;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts.Services;

namespace RETIAMM.Commands
{
    public class DevicePreProtectedDownloadFromServerCommand : RelayCommand<object, object, List<PreProtectedInfo>>
    {
        private Func<IDeviceIdentity> _fIdentity;
        private Func<string> _fFileName;

        public DevicePreProtectedDownloadFromServerCommand(Func<IDeviceIdentity> fIdentity, Func<string> fFileName, Func<bool> fCanExecute)
            : base(fCanExecute)
        {
            _fIdentity = fIdentity;
            _fFileName = fFileName;
        }

        protected override List<PreProtectedInfo> OnExecute(object parameter)
        {
            try
            {
                using (IAMMServiceProxy svcAMM = App.CreateAMMService())
                {
                    DownloadPreProtectedForImageTransferFromServerTask tGetPreProtected = new DownloadPreProtectedForImageTransferFromServerTask(svcAMM, _fIdentity(), _fFileName());
                    ITaskResult<List<PreProtectedInfo>> result = ProgressDialog.Execute(ResourcesHelper.FindResourceString("Synchronization"), tGetPreProtected);

                    if (result.Outcome == null)
                    {
                        MessageBoxEx.ShowError(ResourcesHelper.FindResourceString("DevicePreProtectedNotReceived"));
                    }

                    return result.Outcome;
                }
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