using RETIAMM.Comm.MiniDL.Layers;
using RETIAMM.Comm.Modbus;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class ReadDeviceContentForMiniDLActivityTask : DeviceActivityTaskBaseForMiniDL<Exception>
    {
        public ReadDeviceContentForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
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

                Adapter.ConnectTalker();

                PrepareDefaultValues();
                PreparePendingOperations();
                PerformPendingSequenceOperations();

                if (RETIAMMDebug.DEBUG_COMM_DEMO)
                    MiniDLDemoValuesStore.Instance.AcknowledgeReading(Activity.Device);

                Adapter.DisconnectTalker(Adapter.CurrentSettings);

                asyncResult.SetAsCompleted(null, false);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                try
                {
                    Adapter.DisconnectTalker(Adapter.CurrentSettings.ForForcedDisconnection<ModbusSettings>());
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

            switch (Activity.CurrentSequence.ID)
            {
                case SequenceModelParam.SEQUENCE_DEFAULT:
                    PrepareDefaultValuesForDefaultSequence();
                    break;

                case SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_ADVANCED_MINIDL:
                    PrepareDefaultValuesForAdvancedSequence();
                    break;

                default:
                    throw new NotImplementedException("Invalid Sequence ID " + Activity.CurrentSequence.ID.ToString());
            }
        }

        protected override void PreparePendingOperations()
        {
            switch (Activity.CurrentSequence.ID)
            {
                case SequenceModelParam.SEQUENCE_DEFAULT:
                    PrepareDefaultPendingOperations();
                    break;

                case SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_ADVANCED_MINIDL:
                    PrepareAdvancedPendingOperations();
                    break;

                default:
                    throw new NotImplementedException("Invalid Sequence ID " + Activity.CurrentSequence.ID.ToString());
            }
        }

        private void PrepareDefaultValuesForDefaultSequence()
        {
            IDeviceValues valuesForReading = Activity.Device;

            valuesForReading.QB.UnitMeasure = UnitMeasures.Mc;
            valuesForReading.QM.UnitMeasure = UnitMeasures.Mc;
            valuesForReading.VB.UnitMeasure = UnitMeasures.SMc;
            valuesForReading.VE.UnitMeasure = UnitMeasures.SMc;
            valuesForReading.VM.UnitMeasure = UnitMeasures.Mc;
            valuesForReading.MiniDL.FlowComputer.VolumesVMSet.UnitMeasure = UnitMeasures.Mc;
            valuesForReading.VME.UnitMeasure = UnitMeasures.Mc;
        }

        private void PrepareDefaultPendingOperations()
        {
            DeviceOperationType[] operationsInRightOrder = new DeviceOperationType[]
            {
                //Slave 1
                DeviceOperationType.FWH_G,
                DeviceOperationType.FWL_G,
                DeviceOperationType.SRN_G,
                DeviceOperationType.STA_G,
                DeviceOperationType.DCO_G,
                DeviceOperationType.PTC_G,
                DeviceOperationType.DST_G,
                DeviceOperationType.CLO_G,
                DeviceOperationType.LGS_G,
                DeviceOperationType.BRE_G,
                DeviceOperationType.BRM_G,
                DeviceOperationType.GAS_G,
                DeviceOperationType.DIV_G,
                DeviceOperationType.ADB_R,
                DeviceOperationType.EDB_R,
                DeviceOperationType.UMS_G,
              
                //Slave 2
                DeviceOperationType.S1T_G,
                DeviceOperationType.S1V_G,
                DeviceOperationType.S1S_G,
                DeviceOperationType.S2T_G,
                DeviceOperationType.S2V_G,
                DeviceOperationType.S2S_G,
                DeviceOperationType.LT1_G,
                DeviceOperationType.UT1_G,
                DeviceOperationType.LT2_G,
                DeviceOperationType.UT2_G,
                DeviceOperationType.PIV_G,
                
                //3, 4, 5
                DeviceOperationType.LGI_G,

                // Slave 6
                DeviceOperationType.DES_G,
                DeviceOperationType.GSM_G,
                DeviceOperationType.CAS_G,
                DeviceOperationType.CAL_G,
                DeviceOperationType.APN_G,
                DeviceOperationType.PIN_G,
                DeviceOperationType.PPP_G,
                DeviceOperationType.AL1_G,
                DeviceOperationType.AL2_G,
                DeviceOperationType.RCS_G,
                DeviceOperationType.ICC_G,
                DeviceOperationType.TEL_G,
                DeviceOperationType.CLV_G,
                
                // Slave 8
                DeviceOperationType.QBI_G,
                DeviceOperationType.QMI_G,
                DeviceOperationType.TVB_G,
                DeviceOperationType.TVM_G,
                DeviceOperationType.TVA_G,
                DeviceOperationType.DAN_G,
            };

            foreach (var ope in operationsInRightOrder)
                Activity.CurrentSequence.AddIfSupported(ope);
        }

        private void PrepareDefaultValuesForAdvancedSequence()
        {
            IDeviceValues valuesForReading = Activity.Device;

            valuesForReading.MiniDL.PressureUnit.SetValue(UnitMeasures.Pressure_Bar);
        }

        private void PrepareAdvancedPendingOperations()
        {
            DeviceOperationType[] operationsInRightOrder = new DeviceOperationType[]
            {
                //Slave 1
                DeviceOperationType.PTC_G,
                DeviceOperationType.UMS_G,

                //Slave 2
                DeviceOperationType.DO1_G,
                DeviceOperationType.DO2_G,
                
                // Slave 6
                DeviceOperationType.DIA_G,

                // Slave 8
                DeviceOperationType.DAN_G,
            };

            foreach (var ope in operationsInRightOrder)
                Activity.CurrentSequence.AddIfSupported(ope);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
