using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.Ctr.Attributes;
using RETIAMM.Comm.Ctr.Layers;
using RETIAMM.Comm.Ctr.Types;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Ctr.Fiorentini
{
    public class SacCommunicationTestForFiorentiniExplorerActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        private bool _mustDelay;
        private ModemStatusAttribute _attrStatus;
        private DeviceSacConnectionInfo _deviceSacConnectionBeforeTest;
        private DeviceSacConnectionInfo _deviceSacConnectionAfterTest;
        private bool _isCritical;

        public SacCommunicationTestForFiorentiniExplorerActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _attrStatus = new ModemStatusAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        public void SetDelayOnExecution(bool mustDelay)
        {
            _mustDelay = mustDelay;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            IDeviceOperation opeStartTest = Activity.CurrentSequence.Add(DeviceOperationType.TCO_A);
            opeStartTest.IsCritical = _isCritical;
            try
            {
                IsProgressIndeterminate = true;
                OnProgressChanged(ClientResources.GetResourceString("StartComunicationTest"), 0);

                if (_mustDelay)
                    WaitWithProgress(5, ClientResources.GetResourceString("StartComunicationTest"));

                _deviceSacConnectionBeforeTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacBeforeTest"));

                Adapter.ConnectTalker(Activity.Device.Model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, Activity.Device.CommSessionData.CurrentBaudRate, Activity.Device.Model.StopBits);

                try
                {
                    PerformOperation(opeStartTest);

                    if (opeStartTest.Result == DeviceOperationResult.Successful)
                    {
                        WaitWithProgress(Activity.Device.Model.CommunicationTestAfterWritingDelaySeconds, ClientResources.GetResourceString("CommunicationTestInProgress"));

                        IDeviceOperation opeCheckModemStatus = CreateTemporarySequence().Add(DeviceOperationType.SMO_G);
                        CheckTestResults(opeCheckModemStatus);
                        opeStartTest.SetResult(opeCheckModemStatus.Result, true, opeCheckModemStatus.ResultDescription, opeCheckModemStatus.ResultShortDescription);
                    }
                }
                finally
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                try
                {
                    opeStartTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                }
                catch
                {
                    //intentionally empty
                }

                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<CtrSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        private DeviceSacConnectionInfo GetLastDeviceConnectionWithSac(string progressDescription)
        {
            bool previousIsProgressIndeterminate = IsProgressIndeterminate;
            try
            {
                IsProgressIndeterminate = true;

                if (IsCheckResultsBySacApplicable())
                {
                    OnProgressChanged(progressDescription, 0);
                    WebServiceOutcome<MDMCollegamento[]> outcome = Adapter.AMMService.GetElencoCollegamentiOdierni(Adapter.Device, true);
                    return new DeviceSacConnectionInfo(outcome.Result.With(x => x.FirstOrDefault()), outcome.Outcome == DataOutcomes.Success);
                }
                else
                    return new DeviceSacConnectionInfo(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                return new DeviceSacConnectionInfo(null, false);
            }
            finally
            {
                IsProgressIndeterminate = previousIsProgressIndeterminate;
            }
        }

        private bool HasDeviceBeenConnectedWithSac()
        {
            DateTime dtBeforeTest = _deviceSacConnectionBeforeTest != null && _deviceSacConnectionBeforeTest.IsWebRequestValid && _deviceSacConnectionBeforeTest.Connection != null ? _deviceSacConnectionBeforeTest.Connection.Data : DateTime.Now.AddDays(-1);
            DateTime dtAfterTest = _deviceSacConnectionAfterTest != null && _deviceSacConnectionAfterTest.IsWebRequestValid && _deviceSacConnectionAfterTest.Connection != null ? _deviceSacConnectionAfterTest.Connection.Data : dtBeforeTest;
            return dtAfterTest != dtBeforeTest;
        }

        private bool IsCheckResultsBySacApplicable()
        {
            return !Adapter.Device.MeteringPointID.IsNullOrWhiteSpace()
                    && Adapter.Device.Model.Supports(ModelParam.MDM_SAC_COMM_TEST_RESULT)
                    && Adapter.AMMService.IsSacModuleEnabled
                    && Adapter.AMMService.Status == WebServiceStatus.Online;
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        private static string GetGsmStatusInfoMessage(GsmStatus status)
        {
            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            return string.Format(gsmStatusInfoMask, RETIAMM.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(status));
        }

        private void CheckTestResults(IDeviceOperation opeCheckModemStatus)
        {
            try
            {
                IsProgressIndeterminate = true;
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int cycleCount = 100;

                IDevice device = Activity.Device;
                IDeviceModel model = device.Model;

                for (int i = 1; i <= cycleCount; i++)
                {
                    if (_deviceSacConnectionBeforeTest.IsWebRequestValid)
                        _deviceSacConnectionAfterTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacAfterTest"));

                    if (HasDeviceBeenConnectedWithSac())
                    {
                        opeCheckModemStatus.SetResult(DeviceOperationResult.Successful, true, GetGsmStatusInfoMessage(GsmStatus.CallSuccessful));
                        return;
                    }

                    Adapter.ConnectTalker(model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, device.CommSessionData.CurrentBaudRate, model.StopBits);
                    IDeviceOperation opeGetStatus = ReadModemStatus();
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    ModemStatusForCTRV2 currentStatus = _attrStatus.Status;
                    ModemCallResultForCTRV2 callResult = currentStatus.CallResult;
                    ModemInitializationResultForCTRV2 modemResult = currentStatus.ModemResult;


                    if (modemResult != ModemInitializationResultForCTRV2.Initializing && modemResult != ModemInitializationResultForCTRV2.Undefined)
                    {
                        if (modemResult == ModemInitializationResultForCTRV2.ModemError)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.ErrorOfAccessCommunicationModule));
                            return;
                        }
                        else if (modemResult == ModemInitializationResultForCTRV2.NetworkRegistrationFailed)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.NoNetworkConnection));
                            return;
                        }
                        else if (modemResult == ModemInitializationResultForCTRV2.PINError
                            || modemResult == ModemInitializationResultForCTRV2.PINRequired
                            || modemResult == ModemInitializationResultForCTRV2.PUKError
                            || modemResult == ModemInitializationResultForCTRV2.PUKRequired)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.WrongSIMPIN));
                            return;
                        }
                        else if (modemResult == ModemInitializationResultForCTRV2.SIMError)
                        {
                            opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.SIMNotPresent));
                            return;
                        }
                        else
                        {
                            if (callResult == ModemCallResultForCTRV2.GPRSFailure || callResult == ModemCallResultForCTRV2.GSMFailure)
                            {
                                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.NoNetworkConnection));
                                return;
                            }
                            else if (callResult == ModemCallResultForCTRV2.NoDestination)
                            {
                                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(GsmStatus.NoConnectionWithClient));
                                return;
                            }
                            else if (callResult == ModemCallResultForCTRV2.GPRSEOS || callResult == ModemCallResultForCTRV2.GSMEOS)
                            {
                                opeCheckModemStatus.SetResult(DeviceOperationResult.Successful, true, GetGsmStatusInfoMessage(GsmStatus.CallSuccessful));
                                return;
                            }
                        }
                    }

                    if (i < cycleCount)
                    {
                        int sleepMSecs = IsCheckResultsBySacApplicable() ? 0 : 3;
                        Wait(sleepMSecs, waitMessage);
                    }
                }

                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));
            }
            catch (TaskCanceledException ex)
            {
                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                opeCheckModemStatus.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
            }
        }


        private IDeviceOperation ReadModemStatus()
        {
            IsProgressIndeterminate = false;
            OnProgressChanged(ClientResources.GetResourceString("VerifyInProgress"), 20);

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationType.SMO_G);
            if (!CanPerform(opeGetStatus.Description, 30))
            {
                throw new TaskCanceledException();
            }

            PerformOperation(opeGetStatus, _attrStatus);
            OnProgressChanged(opeGetStatus.Description, 50);

            return opeGetStatus;
        }

        private class DeviceSacConnectionInfo
        {
            public DeviceSacConnectionInfo(MDMCollegamento connection, bool isWebRequestValid)
            {
                Connection = connection;
                IsWebRequestValid = isWebRequestValid;
            }

            public MDMCollegamento Connection { get; private set; }
            public bool IsWebRequestValid { get; private set; }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
