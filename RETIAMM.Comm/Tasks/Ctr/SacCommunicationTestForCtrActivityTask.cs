using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.Ctr.Attributes;
using RETIAMM.Comm.Ctr.Layers;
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

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class SacCommunicationTestForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        private bool _mustDelay;
        private CommunicationStatusAttribute _attrStatus;
        private DeviceSacConnectionInfo _deviceSacConnectionBeforeTest;
        private DeviceSacConnectionInfo _deviceSacConnectionAfterTest;
        private bool _isCritical;

        public SacCommunicationTestForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _attrStatus = new CommunicationStatusAttribute(Activity.Device);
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

                Adapter.ConnectTalker(Activity.Device.Model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries,
                                            Activity.Device.CommSessionData.CurrentBaudRate, Activity.Device.Model.StopBits);

                try
                {
                    PerformOperation(opeStartTest);

                    if (opeStartTest.Result == DeviceOperationResult.Successful)
                    {
                        WaitWithProgress(Activity.Device.Model.CommunicationTestAfterWritingDelaySeconds, ClientResources.GetResourceString("CommunicationTestInProgress"));

                        IDeviceOperation opeCheckCommTest = CreateTemporarySequence().Add(DeviceOperationType.COM_G);
                        CheckTestResults(opeCheckCommTest);
                        opeStartTest.SetResult(opeCheckCommTest.Result, true, opeCheckCommTest.ResultDescription, opeCheckCommTest.ResultShortDescription);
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

        private void CheckTestResults(IDeviceOperation opeCheckCommTest)
        {
            try
            {
                string waitMessage = ClientResources.GetResourceString("CommunicationTestInProgress");

                int cycleCount = 20;

                IDevice device = Activity.Device;
                IDeviceModel model = device.Model;

                for (int i = 1; i <= cycleCount; i++)
                {
                    if (_deviceSacConnectionBeforeTest.IsWebRequestValid)
                        _deviceSacConnectionAfterTest = GetLastDeviceConnectionWithSac(ClientResources.GetResourceString("CheckingDeviceConnectionsOnSacAfterTest"));

                    if (HasDeviceBeenConnectedWithSac())
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, GetGsmStatusInfoMessage(GsmStatus.CallSuccessful));
                        return;
                    }

                    Adapter.ConnectTalker(model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, device.CommSessionData.CurrentBaudRate, model.StopBits);
                    IDeviceOperation opeGetStatus = ReadStatus();
                    Adapter.DisconnectTalker(Adapter.CurrentSettings);

                    GsmStatus currentStatus = _attrStatus.Status;

                    if (currentStatus == GsmStatus.ErrorOfAccessCommunicationModule
                        || currentStatus == GsmStatus.ErrorCommunicationModuleConfiguration
                        || currentStatus == GsmStatus.InsufficientField
                        || currentStatus == GsmStatus.NoNetworkConnection
                        || currentStatus == GsmStatus.NoConnectionWithClient
                        || currentStatus == GsmStatus.CallUnsuccessful
                        || currentStatus == GsmStatus.ConfigurationError
                        || currentStatus == GsmStatus.SIMNotPresent
                        || currentStatus == GsmStatus.WrongSIMPIN
                        || currentStatus == GsmStatus.WrongCCID)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, GetGsmStatusInfoMessage(currentStatus));
                        return;
                    }
                    else if (currentStatus == GsmStatus.CallSuccessful)
                    {
                        opeCheckCommTest.SetResult(DeviceOperationResult.Successful, true, GetGsmStatusInfoMessage(GsmStatus.CallSuccessful));
                        return;
                    }

                    if (i < cycleCount)
                    {
                        IsProgressIndeterminate = true;
                        Wait(13, waitMessage);
                    }

                }

                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, true, ClientResources.GetResourceString("OperationTimeout"));

            }
            catch (TaskCanceledException)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ClientResources.GetResourceString("OperationCanceled"));
                //intentionally not rethrown
            }
            catch (Exception ex)
            {
                opeCheckCommTest.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
                throw;
            }
        }

        private IDeviceOperation ReadStatus()
        {
            IsProgressIndeterminate = false;
            OnProgressChanged(ClientResources.GetResourceString("VerifyInProgress"), 20);

            string gsmStatusInfoMask = ClientResources.GetResourceString("GsmStatusInfoMask");
            Func<string> getGsmInfoMessage = () => string.Format(gsmStatusInfoMask, RETIAMM.Resources.Comm.ResourcesHelper.GetLocalizedDBDescription(_attrStatus.Status));

            IDeviceSequence sequence = CreateTemporarySequence();

            IDeviceOperation opeGetStatus = sequence.Add(DeviceOperationType.COM_G);
            if (!CanPerform(getGsmInfoMessage(), 30))
            {
                throw new TaskCanceledException();
            }

            PerformOperation(opeGetStatus, _attrStatus);
            OnProgressChanged(getGsmInfoMessage(), 50);

            opeGetStatus.ResultDescription = getGsmInfoMessage();

            Wait(2, getGsmInfoMessage());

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
