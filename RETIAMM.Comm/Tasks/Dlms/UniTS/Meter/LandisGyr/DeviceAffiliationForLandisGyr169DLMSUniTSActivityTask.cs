using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Comm.Dlms.Methods.UniTS.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS.Meter.LandisGyr
{
    public class DeviceAffiliationForLandisGyr169DLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        private PM1NetworkStatusForUniTSAttribute _pm1NetworkStatus;
        private PM1LogBookCaptureObjectsForUniTSAttribute _pm1LogBookCaptureObjects;
        private PM1LogBookEntriesInUseForUniTSAttribute _pm1LogBookEntriesInUse;
        private PM1AffiliationParamsForUniTSAttribute _pm1AffiliationParams;
        private bool _isCritical;

        public DeviceAffiliationForLandisGyr169DLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity, bool isCritical)
            : base(adapter, activity)
        {
            _pm1NetworkStatus = new PM1NetworkStatusForUniTSAttribute(Activity.Device);
            _pm1LogBookCaptureObjects = new PM1LogBookCaptureObjectsForUniTSAttribute(Activity.Device);
            _pm1LogBookEntriesInUse = new PM1LogBookEntriesInUseForUniTSAttribute(Activity.Device);
            _pm1AffiliationParams = new PM1AffiliationParamsForUniTSAttribute(Activity.Device);
            _isCritical = isCritical;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalkerWithIdentity(false, null);

                PerformAffiliation();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        private void PerformAffiliation()
        {
            IDeviceOperation opeAffiliation = Activity.CurrentSequence.Add(DeviceOperationType.MAS_A);
            opeAffiliation.IsCritical = _isCritical;

            try
            {
                IsProgressIndeterminate = true;

                //Lettura Modulo RF
                IDeviceOperation opeGetNetworkStatus = ReadNetworkStatus(0);
                if (opeGetNetworkStatus.Result != DeviceOperationResult.Successful)
                {
                    throw new InvalidOperationException(opeGetNetworkStatus.ResultDescription);
                }

                if (!_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.RFMode))
                {
                    //Modulo RF disattivo, lo attivo
                    IDeviceOperation opeCommutation = PM1RFCommutation(10);                    
                    if (opeCommutation.Result != DeviceOperationResult.Successful)
                    {
                        throw new InvalidOperationException(ClientResources.GetResourceString("RFModeNotActive"));
                    }
                }

                //Verifica stato orfano
                if (!_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano))
                {
                    //Devo portare il dispositivo in Modo Orfano
                    IDeviceOperation opeCommutation = PM1OrphanCommutation(20);
                    if (opeCommutation.Result != DeviceOperationResult.Successful)
                    {
                        throw new InvalidOperationException(ClientResources.GetResourceString("OrphanModeNotActive")); 
                    }
                }

                PerformCAffiliation(opeAffiliation);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<DLMSSettings>());
                }
                catch
                {
                    //intentionally empty
                }

                opeAffiliation.SetResult(DeviceOperationResult.Unsuccessful, false, ex.Message);
            }
        }

        private IDeviceOperation PM1RFCommutation(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("SwitchPM1ToActive"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeCommutation = CreateTemporarySequence().Add(DeviceOperationType.MRF_A);
            UniTSPM1NetworkStatusModeFlags flg = new UniTSPM1NetworkStatusModeFlags();
            flg.SetFlag(DLMSPM1NetworkStatusMode.RFMode, true);
            Activity.ValuesForWriting.PM1NetworkStatus.SetValue(flg);
            PM1CommutationForUniTSMethod methodCommutation = new PM1CommutationForUniTSMethod(Activity.Device);
            PerformOperation(opeCommutation, methodCommutation);

            return opeCommutation;
        }

        private IDeviceOperation PM1OrphanCommutation(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("SwitchPM1ToOrphan"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeCommutation = CreateTemporarySequence().Add(DeviceOperationType.MCO_A);
            UniTSPM1NetworkStatusModeFlags flg = new UniTSPM1NetworkStatusModeFlags();
            flg.SetFlag(DLMSPM1NetworkStatusMode.Orfano, true);
            Activity.ValuesForWriting.PM1NetworkStatus.SetValue(flg);
            PM1OrphanCommutationForUniTSMethod methodCommutation = new PM1OrphanCommutationForUniTSMethod(Activity.Device);
            PerformOperation(opeCommutation, methodCommutation);

            return opeCommutation;
        }

        private void PerformCAffiliation(IDeviceOperation opeAffiliation)
        {
            IsProgressIndeterminate = false;

            ReadAffiliationParams(30);
            ResetPM1LogBook(40);

            StartAffiliation(opeAffiliation, 100);

            if (opeAffiliation.Result == DeviceOperationResult.Successful)
            {
                TimeSpan tsTimeout = TimeSpan.FromMinutes(_pm1AffiliationParams.Value.MaxDurationMinutes);
                Stopwatch sw = Stopwatch.StartNew();
                try
                {
                    IsProgressIndeterminate = true;
                    string waitMessage = ClientResources.GetResourceString("WaitingForAffiliationOutcome");
                    OnProgressChanged(waitMessage, 0);
                    IsProgressIndeterminate = false;

                    bool timeoutOccurred = true;
                    while (sw.Elapsed < tsTimeout)
                    {
                        OnProgressChanged(ClientResources.GetResourceString("VerifyAffiliationOutcome"), 30);

                        IDeviceOperation opeGetNetworkStatus = ReadNetworkStatus(60);
                        if (opeGetNetworkStatus.Result == DeviceOperationResult.Successful && !_pm1NetworkStatus.Value.GetFlag(DLMSPM1NetworkStatusMode.Orfano))
                        {
                            //Il dispositivo ha lasciato lo stato orfano
                            //Leggo i dettagli dell'affiliazione
                            IDeviceOperation opeGetPM1LogBookCaptureObjects = ReadPM1LogBookCaptureObjects(90);
                            
                            timeoutOccurred = false;
                            opeAffiliation.SetResult(DeviceOperationResult.Successful, true, opeGetPM1LogBookCaptureObjects.Result == DeviceOperationResult.Successful  && !opeGetPM1LogBookCaptureObjects.ResultDescription.IsNullOrEmpty() ? opeGetPM1LogBookCaptureObjects.ResultDescription : ClientResources.GetResourceString("AffiliationOutcomeSuccessful"));
                            break;
                        }
                        else
                        {
                            WaitWithProgress(5, waitMessage);
                        }
                    }

                    if (timeoutOccurred)
                    {
                        throw new TimeoutException(string.Format(ClientResources.GetResourceString("OperationTimeoutMask"), _pm1AffiliationParams.Value.MaxDurationMinutes));
                    }
                }
                finally
                {
                    sw.Stop();
                }
            }
        }
       
        private IDeviceOperation ReadNetworkStatus(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("CheckingRFMode"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetNetworkStatus = CreateTemporarySequence().Add(DeviceOperationType.MRF_G);
            PerformOperation(opeGetNetworkStatus, _pm1NetworkStatus);
            return opeGetNetworkStatus;
        }

        private void ReadAffiliationParams(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("ReadingAffiliationParameters"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetParams = CreateTemporarySequence().Add(DeviceOperationType.MAP_G);
            PerformOperation(opeGetParams, _pm1AffiliationParams);
            if (opeGetParams.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetParams.ResultDescription);
        }

        private void ResetPM1LogBook(int percentage)
        {
            IDeviceOperation opePM1LogBookReset = CreateTemporarySequence().Add(DeviceOperationType.RPL_A);
            if (!CanPerform(opePM1LogBookReset.Description, percentage))
                throw new TaskCanceledException();

            PerformOperation(opePM1LogBookReset);
            //Il log non è essenziale
            //if (opePM1LogBookReset.Result != DeviceOperationResult.Successful)
              //  throw new InvalidOperationException(opePM1LogBookReset.ResultDescription);
        }

        private void ReadPM1LogBookEntriesInUse(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("ReadingLogBook"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetLogBookEntriesInUse = CreateTemporarySequence().Add(DeviceOperationType.LB1_G);
            PerformOperation(opeGetLogBookEntriesInUse,_pm1LogBookEntriesInUse);

            if (opeGetLogBookEntriesInUse.Result != DeviceOperationResult.Successful)
                throw new InvalidOperationException(opeGetLogBookEntriesInUse.ResultDescription);
        }

        private IDeviceOperation ReadPM1LogBookCaptureObjects(int percentage)
        {
            if (!CanPerform(ClientResources.GetResourceString("ReadingLogBook"), percentage))
                throw new TaskCanceledException();

            IDeviceOperation opeGetPM1LogBookCaptureObjects = CreateTemporarySequence().Add(DeviceOperationType.DL1_G);

            PerformOperation(opeGetPM1LogBookCaptureObjects, _pm1LogBookCaptureObjects);

            if (opeGetPM1LogBookCaptureObjects.Result == DeviceOperationResult.Successful && _pm1LogBookCaptureObjects.Value!=null)
            {
                PM1LogBookCaptureObjects captureObjects = _pm1LogBookCaptureObjects.Value.OrderByDescending(x => x.UnixTime).FirstOrDefault();
                if (captureObjects != null)
                {
                    string peerLdn = DLMSSystemTitle.ToLDN(captureObjects.PeerMacAddress);
                    opeGetPM1LogBookCaptureObjects.ResultDescription = string.Format(ClientResources.GetResourceString("PM1LogBookResultMask"), 
                                                                                        peerLdn, 
                                                                                        captureObjects.ReceivedRSSI, 
                                                                                        captureObjects.PhyTransmittingERPower);
                }
            }

            return opeGetPM1LogBookCaptureObjects;
        }

        private IDeviceOperation StartAffiliation(IDeviceOperation opeAffiliation, int percentage)
        {
            OnProgressChanged(ClientResources.GetResourceString("StartAffiliationProcedure"), percentage);
            PerformOperation(opeAffiliation, new PM1ActivateAffiliationMethod(Activity.Device));
            return opeAffiliation;
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}