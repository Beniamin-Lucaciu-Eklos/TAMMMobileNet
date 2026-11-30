using RETIAMM.BL.Synchronization;
using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.Helpers;
using System;

namespace RETIAMM.Commands
{
    public class DeviceKeysDownloadFromServerCommand : RelayCommand<object, object, MDMSecurityKeys>
    {
        private Func<IDeviceIdentity> _getIdentity;
        private Func<IAMMServiceProxy> _createAMMService;
        private Func<bool> _getIsDoUIResult;

        public DeviceKeysDownloadFromServerCommand(Func<IDeviceIdentity> getIdentity,
                                                   Func<IAMMServiceProxy> createAMMService,
                                                   Func<bool> getIsDoUIResult,
                                                   Func<bool> fCanExecute)
            : base(fCanExecute)
        {
            _getIdentity = getIdentity;
            _createAMMService = createAMMService;
            _getIsDoUIResult = getIsDoUIResult;
        }

        protected override MDMSecurityKeys OnExecute(object parameter)
        {
            try
            {
                using (var svcAMM = _createAMMService())
                {
                    DownloadDeviceKeysFromServerTask tGetKeys = new DownloadDeviceKeysFromServerTask(svcAMM, _getIdentity());
                    ITaskResult<MDMSecurityKeys> result = ProgressDialog.Execute(ResourcesHelper.FindResourceString("Synchronization"), tGetKeys);

                    if (_getIsDoUIResult())
                    {
                        if (result.Outcome.WSKeys == null)
                        {
                            MessageBoxEx.ShowError(ResourcesHelper.FindResourceString("NoDeviceKeyReceived"));
                        }
                        else
                        {
                            MessageBoxEx.ShowInformation(ResourcesHelper.FindResourceString("OneDeviceKeyDownloaded"));
                        }
                    }

                    if (result.Exception != null)
                        throw result.Exception;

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
