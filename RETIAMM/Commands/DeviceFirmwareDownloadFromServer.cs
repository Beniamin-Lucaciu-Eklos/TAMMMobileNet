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
using RETIAMM.BL.Synchronization;
using RETIAMM.BL.Devices;
using RETIAMM.Contracts.Apm;
using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Services;

namespace RETIAMM.Commands
{
    public class DeviceFirmwareDownloadFromServerCommand : RelayCommand<object, object, FirmwareVersion>
    {
        private DeviceModelNames _modelName;
        private string _fileName;

        public DeviceFirmwareDownloadFromServerCommand(DeviceModelNames modelName, string fileName, Func<bool> fCanExecute)
            : base(fCanExecute)
        {
            _modelName = modelName;
            _fileName = fileName;
        }

        protected override FirmwareVersion OnExecute(object parameter)
        {
            try
            {
                using (IAMMServiceProxy svcAMM = App.CreateAMMService())
                {
                    DownloadDeviceFirmwareFromServerTask tGetFirmware = new DownloadDeviceFirmwareFromServerTask(svcAMM, _modelName, _fileName);
                    ITaskResult<FirmwareVersion> result = ProgressDialog.Execute(ResourcesHelper.FindResourceString("Synchronization"), tGetFirmware);

                    if (result.Outcome == null)
                    {
                        MessageBoxEx.ShowError(ResourcesHelper.FindResourceString("DeviceFirmwareNotReceived"));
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