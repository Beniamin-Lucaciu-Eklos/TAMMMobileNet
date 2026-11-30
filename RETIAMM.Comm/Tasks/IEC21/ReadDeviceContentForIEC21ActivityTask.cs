using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.IEC21;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Apm;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Apm;
using RETIAMM.Common;
using RETIAMM.Comm.IEC21.Layers;

namespace RETIAMM.Comm.Tasks.IEC21
{
    public class ReadDeviceContentForIEC21ActivityTask : DeviceActivityTaskBaseForIEC21<Exception>
    {
        public ReadDeviceContentForIEC21ActivityTask(IEC21DeviceAdapter adapter, IDeviceActivity activity)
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

                if (Activity.Adapter.Device.Model.Name == DeviceModelNames.CEWE_PROMETER)
                {
                    Adapter.ConnectTalker(IEC21Settings.DefaultTimeout, IEC21Settings.DefaultRetries, null,
                                            IEC21Settings.DefaultCeweBaudRate, IEC21Settings.DefaultCeweStopBits, IEC21Settings.DefaultCeweHandshake);
                }
                else
                {
                    Adapter.ConnectTalker(IEC21Settings.DefaultTimeout, IEC21Settings.DefaultRetries, null,
                                            IEC21Settings.DefaultMetersitBaudRate, IEC21Settings.DefaultMetersitStopBits, IEC21Settings.DefaultMetersitHandshake);
                }

                PreparePendingOperations();
                PerformPendingSequenceOperations();

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<IEC21Settings>());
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
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
