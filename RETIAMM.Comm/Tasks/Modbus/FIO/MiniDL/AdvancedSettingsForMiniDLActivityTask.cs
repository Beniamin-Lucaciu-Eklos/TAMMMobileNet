using RETIAMM.Comm.Modbus;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class AdvancedSettingsForMiniDLActivityTask : DeviceActivityTaskBaseForMiniDL<Exception>
    {
        public AdvancedSettingsForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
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

                switch (Activity.CurrentSequence.ID)
                {
                    case SequenceModelParam.SEQUENCE_ID_MINIDL_ADVANCED_SETTINGS_GENERAL:
                        PreparePendingOperationsForGeneralSettings();
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_MINIDL_ADVANCED_SETTINGS_DIGITAL_IO:
                        PreparePendingOperationsForDigitalIO();
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_MINIDL_ADVANCED_SETTINGS_ANALYSIS_DATA:
                        PreparePendingOperationsForAnalysisData(this);
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_START:
                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_FIRST_POINT:
                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_SECOND_POINT:
                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_SAVE:
                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_CANCEL:
                        PerformCalibrationStep();
                        break;

                    default:
                        throw new ArgumentException("Unknown Activity.CurrentSequence.ID:" + Activity.CurrentSequence.ID.ToString());
                }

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

        private void PerformCalibrationStep()
        {
            IDeviceOperation opeCalibration = null;

            try
            {
                switch (Activity.CurrentSequence.ID)
                {
                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_START:
                        opeCalibration = PreparePendingOperation(DeviceOperationType.CLB_A, true);
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_FIRST_POINT:
                        opeCalibration = PreparePendingOperation(DeviceOperationType.CLF_A, true);
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_SECOND_POINT:
                        opeCalibration = PreparePendingOperation(DeviceOperationType.CLS_A, true);
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_SAVE:
                        opeCalibration = PreparePendingOperation(DeviceOperationType.CLE_A, true);
                        PerformPendingSequenceOperations();
                        break;

                    case SequenceModelParam.SEQUENCE_ID_MINIDL_CALIBRATION_CANCEL:
                        opeCalibration = PreparePendingOperation(DeviceOperationType.CLC_A, true);
                        PerformPendingSequenceOperations();
                        break;

                    default:
                        throw new ArgumentException("Unknown Activity.CurrentSequence.ID:" + Activity.CurrentSequence.ID.ToString());
                }
            }
            catch (Exception ex)
            {
                if (opeCalibration != null)
                    opeCalibration.SetResult(DeviceOperationResult.Unsuccessful, true, ex.Message);
                else
                    throw;
            }
        }

        private void PreparePendingOperationsForGeneralSettings()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationType.PTC_S, valuesForWriting.MiniDL.PlantCode.Value.ToStringNullIfZero() != device.MiniDL.PlantCode.Value.ToStringNullIfZero());

            if (valuesForWriting.MiniDL.IsImmediateClockAlignmentNeeded.Value)
            {
                valuesForWriting.LocalTime.SetValue(DateTime.Now);
                PreparePendingOperation(DeviceOperationType.CLO_S, true);
                PreparePendingOperation(DeviceOperationType.CLX_A, true);
            }

            PreparePendingOperation(DeviceOperationType.UMS_S, true);
        }

        private void PreparePendingOperationsForDigitalIO()
        {
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            bool isDigitalInputsSettingsNeeded = false;

            if (valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value != null
                && device.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value != null
                &&
                (valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.DigitalInput1AlarmTypes != device.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.DigitalInput1AlarmTypes
                    || valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.DigitalInput2AlarmTypes != device.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.DigitalInput2AlarmTypes
                    || valuesForWriting.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.Duration != device.MiniDL.DigitalInputsAlarmsAndEventsSettings.Value.Duration))
            {
                isDigitalInputsSettingsNeeded = true;
            }
            PreparePendingOperation(DeviceOperationType.DIA_S, isDigitalInputsSettingsNeeded);

            bool isDigitalOutput1SettingsNeeded = valuesForWriting.MiniDL.DigitalOutput1Settings.Mode.Value != device.MiniDL.DigitalOutput1Settings.Mode.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput1Settings.Prescaler.Value != device.MiniDL.DigitalOutput1Settings.Prescaler.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput1Settings.CommandState.Value != device.MiniDL.DigitalOutput1Settings.CommandState.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput1Settings.CommandLength.Value != device.MiniDL.DigitalOutput1Settings.CommandLength.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput1Settings.CommandPeriod.Value != device.MiniDL.DigitalOutput1Settings.CommandPeriod.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.Value != device.MiniDL.DigitalOutput1Settings.DiagnosticsFlags.Value;
            PreparePendingOperation(DeviceOperationType.DO1_S, isDigitalOutput1SettingsNeeded);

            bool isDigitalOutput2SettingsNeeded = valuesForWriting.MiniDL.DigitalOutput2Settings.Mode.Value != device.MiniDL.DigitalOutput2Settings.Mode.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput2Settings.Prescaler.Value != device.MiniDL.DigitalOutput2Settings.Prescaler.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput2Settings.CommandState.Value != device.MiniDL.DigitalOutput2Settings.CommandState.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput2Settings.CommandLength.Value != device.MiniDL.DigitalOutput2Settings.CommandLength.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput2Settings.CommandPeriod.Value != device.MiniDL.DigitalOutput2Settings.CommandPeriod.Value
                                                    || valuesForWriting.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.Value != device.MiniDL.DigitalOutput2Settings.DiagnosticsFlags.Value;
            PreparePendingOperation(DeviceOperationType.DO2_S, isDigitalOutput2SettingsNeeded);
        }

        public static void PreparePendingOperationsForAnalysisData(DeviceActivityTaskBaseForMiniDL<Exception> task)
        {
            IDeviceActivity activity = task.Activity;
            IDeviceValues valuesForWriting = activity.ValuesForWriting;
            IDevice device = activity.Device;

            bool isAnalysisDataSupported = device.Model.Supports(DeviceOperationType.DAN_S);
            if (isAnalysisDataSupported)
            {
                bool isAnalysisDataNeeded = !device.MiniDL.AnalysisData.TS.IsValid
                                     || !device.MiniDL.AnalysisData.PS.IsValid
                                     || !device.MiniDL.AnalysisData.THS.IsValid
                                     || !device.MiniDL.AnalysisData.TGR.IsValid
                                     || !device.MiniDL.AnalysisData.PGR.IsValid
                                     || !device.MiniDL.AnalysisData.N2.IsValid
                                     || !device.MiniDL.AnalysisData.CO.IsValid
                                     || !device.MiniDL.AnalysisData.CO2.IsValid
                                     || !device.MiniDL.AnalysisData.GRGR.IsValid
                                     || !device.MiniDL.AnalysisData.H2.IsValid
                                     || !device.MiniDL.AnalysisData.HV.IsValid
                                     || !device.MiniDL.AnalysisData.PD.IsValid
                                     || !device.MiniDL.AnalysisData.RHOS.IsValid
                                     || !device.MiniDL.AnalysisData.TD.IsValid
                                     || !device.MiniDL.AnalysisData.TH.IsValid
                                     || !device.MiniDL.AnalysisData.ZFormula.IsValid
                                     || !device.MiniDL.AnalysisData.ZSP.IsValid
                                     || valuesForWriting.MiniDL.AnalysisData.TS.Value != device.MiniDL.AnalysisData.TS.Value
                                     || valuesForWriting.MiniDL.AnalysisData.PS.Value != device.MiniDL.AnalysisData.PS.Value
                                     || valuesForWriting.MiniDL.AnalysisData.THS.Value != device.MiniDL.AnalysisData.THS.Value
                                     || valuesForWriting.MiniDL.AnalysisData.TGR.Value != device.MiniDL.AnalysisData.TGR.Value
                                     || valuesForWriting.MiniDL.AnalysisData.PGR.Value != device.MiniDL.AnalysisData.PGR.Value
                                     || valuesForWriting.MiniDL.AnalysisData.N2.Value != device.MiniDL.AnalysisData.N2.Value
                                     || valuesForWriting.MiniDL.AnalysisData.CO.Value != device.MiniDL.AnalysisData.CO.Value
                                     || valuesForWriting.MiniDL.AnalysisData.CO2.Value != device.MiniDL.AnalysisData.CO2.Value
                                     || valuesForWriting.MiniDL.AnalysisData.GRGR.Value != device.MiniDL.AnalysisData.GRGR.Value
                                     || valuesForWriting.MiniDL.AnalysisData.H2.Value != device.MiniDL.AnalysisData.H2.Value
                                     || valuesForWriting.MiniDL.AnalysisData.HV.Value != device.MiniDL.AnalysisData.HV.Value
                                     || valuesForWriting.MiniDL.AnalysisData.PD.Value != device.MiniDL.AnalysisData.PD.Value
                                     || valuesForWriting.MiniDL.AnalysisData.RHOS.Value != device.MiniDL.AnalysisData.RHOS.Value
                                     || valuesForWriting.MiniDL.AnalysisData.TD.Value != device.MiniDL.AnalysisData.TD.Value
                                     || valuesForWriting.MiniDL.AnalysisData.TH.Value != device.MiniDL.AnalysisData.TH.Value
                                     || valuesForWriting.MiniDL.AnalysisData.ZFormula.Value != device.MiniDL.AnalysisData.ZFormula.Value
                                     || valuesForWriting.MiniDL.AnalysisData.ZSP.Value != device.MiniDL.AnalysisData.ZSP.Value;

                task.PreparePendingOperation(DeviceOperationType.DAN_S, isAnalysisDataNeeded);
            }
        }

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}