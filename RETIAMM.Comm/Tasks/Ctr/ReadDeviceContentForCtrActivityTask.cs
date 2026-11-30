using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Comm.Ctr;
using RETIAMM.Contracts.Devices.Readings.Trace;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Comm.Ctr.Layers;

namespace RETIAMM.Comm.Tasks.Ctr
{
    public class ReadDeviceContentForCtrActivityTask : DeviceActivityTaskBaseForCtr<Exception>
    {
        public ReadDeviceContentForCtrActivityTask(CtrDeviceAdapter adapter, IDeviceActivity activity)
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

                Adapter.ConnectTalker(Activity.Device.Model.KeyC, CtrSettings.DefaultTimeout, CtrSettings.DefaultRetries, Activity.Device.CommSessionData.CurrentBaudRate, Activity.Device.Model.StopBits);

                PrepareDefaultValues();
                PreparePendingOperations();
                PerformPendingSequenceOperations(Activity.CurrentSequence);
                ApplySimOnChipStrategy();

                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                    CtrDemoValuesStore.Instance.AcknowledgeReading(Activity.Device);

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<CtrSettings>());
                }
                catch
                {
                    //intentionally empty
                }
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }

        protected override void PrepareDefaultValues()
        {
            IDeviceValues valuesForReading = Activity.Device;

            valuesForReading.VB.UnitMeasure = UnitMeasures.SMc;
            valuesForReading.VE.UnitMeasure = UnitMeasures.SMc;
            valuesForReading.VM.UnitMeasure = UnitMeasures.Mc;
            valuesForReading.QB.UnitMeasure = UnitMeasures.Mc;
            valuesForReading.QM.UnitMeasure = UnitMeasures.Mc;
        }

        protected override void PreparePendingOperations()
        {
            //Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PDR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SRN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.SRC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.GDI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.ICC_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TEL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.APN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.BTR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.GAS_G); //prima del risveglio perchè serve per determinare l'ora di risveglio
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CAL_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CLO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DCO_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DIS_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DST_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.FWV_G);            
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.GSM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PIN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.RCR_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.STA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TVB_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TVA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TVM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.LBM_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.QMI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.QMH_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.QBI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.QBH_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PRI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PRH_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TEI_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.TEH_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.CLA_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.DAN_G);
            Activity.CurrentSequence.AddIfSupported(DeviceOperationType.PIV_G);
        } 
        
        
        private void ApplySimOnChipStrategy()
        {
            if (Activity.Device.Model.Supports(ModelParam.SIM_ON_CHIP)){
                IDeviceValues valuesForReading = Activity.Device;

                bool IsExternalSimMode = !valuesForReading.IsSimOnChip.Value;

                if (IsExternalSimMode)
                {
                    valuesForReading.ICCID.SetValue(valuesForReading.ICCID2.Value, valuesForReading.ICCID2.ValueException);
                    valuesForReading.SimTelephoneNumber.SetValue(valuesForReading.SimTelephoneNumber2.Value, valuesForReading.SimTelephoneNumber2.ValueException);
                    valuesForReading.SimPin.SetValue(valuesForReading.SimPin2.Value, valuesForReading.SimPin2.ValueException);
                    valuesForReading.Apn.SetValue(valuesForReading.Apn2.Value, valuesForReading.Apn2.ValueException);
                    valuesForReading.Username.SetValue(valuesForReading.Username2.Value, valuesForReading.Username2.ValueException);
                    valuesForReading.Password.SetValue(valuesForReading.Password2.Value, valuesForReading.Password2.ValueException);
                }

            }
        }   
    }
}