using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Dlms.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Dlms.UniTS
{
    public class ReadDeviceContentForDLMSUniTSActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public ReadDeviceContentForDLMSUniTSActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                IsProgressIndeterminate = true;
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                Adapter.ConnectTalkerWithIdentity(false, null);

                PrepareDefaultValues();
                PreparePendingOperations();
                PerformPendingSequenceOperations();

                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                    DLMSDemoValuesStore.Instance.AcknowledgeReading(Activity.Device);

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

        protected override void PrepareDefaultValues()
        {
            IDeviceValues valuesForReading = Activity.Device;

            valuesForReading.VB.UnitMeasure = UnitMeasures.SMc;
            valuesForReading.VE.UnitMeasure = UnitMeasures.SMc;
            valuesForReading.VM.UnitMeasure = UnitMeasures.Mc;
        }

        protected override void PreparePendingOperations()
        {
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PDR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.IMS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CHP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.BTR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CAL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PS1_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DCO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DIS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TZO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DST_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.FWV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.GAS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.GSM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TXP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.MRF_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PIN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PPP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PLM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.LBM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.LBE_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SAC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CAS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.STA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TVA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TVB_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TVM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PGV_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SGC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TAT_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.VEP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CVL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.VCC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.LTP_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.NED_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.EDL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.WHL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.BLL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TEI_G);

            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.NTW_G);

#if DEBUG
            //Activity.Sequence.AddIfSupported(DeviceOperationType.DBG_A);
            //Activity.Sequence.AddIfSupported(DeviceOperationType.DBG_G);
#endif            
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}