using RETIAMM.Common;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Logging;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Logging;
using RETIAMM.Contracts.Devices.Readings.Alarms;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Alarms;
using RETIAMM.Contracts.Devices.Readings.Events;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Readings.Events;
using RETIAMM.Comm.Modbus.Attributes.FIO.MiniDL.Alarms;
using RETIAMM.Common.Apm;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus;
using RETIAMM.Comm.Modbus.Layers;

namespace RETIAMM.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class ReadingsForMiniDLActivityTask : DeviceActivityTaskBaseForMiniDL<Exception>
    {
        private bool _isCollectingPartialResults;

        public ReadingsForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                Activity.CurrentSequence.RemoveAll();

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    _isCollectingPartialResults = false;

                    IsProgressIndeterminate = true;
                    if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                        throw new TaskCanceledException();

                    Adapter.ConnectTalker();

                    IDeviceValues valuesForWriting = Activity.ValuesForWriting;

                    if (valuesForWriting.IsLogSlave3ToBeDownloaded.Value)
                    {
                        IDeviceOperation ope = this.Activity.CurrentSequence.Add(DeviceOperationType.LS3_R);
                        MiniDLDownloadedLogRecords downloadedRecords = DownloadLogBySlave(ModbusSlaves.Slave3, ope);
                        if (ope.Result == DeviceOperationResult.Successful)
                            Activity.Device.MiniDL.LogsSlave3.SetValue(downloadedRecords);
                    }

                    IsProgressIndeterminate = true;
                    if (!_isCollectingPartialResults && valuesForWriting.IsLogSlave4ToBeDownloaded.Value)
                    {
                        IDeviceOperation ope = this.Activity.CurrentSequence.Add(DeviceOperationType.LS4_R);
                        MiniDLDownloadedLogRecords downloadedRecords = DownloadLogBySlave(ModbusSlaves.Slave4, ope);
                        if (ope.Result == DeviceOperationResult.Successful)
                            Activity.Device.MiniDL.LogsSlave4.SetValue(downloadedRecords);
                    }

                    IsProgressIndeterminate = true;
                    if (!_isCollectingPartialResults && valuesForWriting.IsLogSlave5ToBeDownloaded.Value)
                    {
                        IDeviceOperation ope = this.Activity.CurrentSequence.Add(DeviceOperationType.LS5_R);
                        MiniDLDownloadedLogRecords downloadedRecords = DownloadLogBySlave(ModbusSlaves.Slave5, ope);
                        if (ope.Result == DeviceOperationResult.Successful)
                            Activity.Device.MiniDL.LogsSlave5.SetValue(downloadedRecords);
                    }

                    IsProgressIndeterminate = true;
                    if (!_isCollectingPartialResults && valuesForWriting.IsAlarmsDatabaseToBeDownloaded.Value)
                    {
                        DownloadAlarmsDatabase();
                    }

                    IsProgressIndeterminate = true;
                    if (!_isCollectingPartialResults && valuesForWriting.IsEventsDatabaseToBeDownloaded.Value)
                    {
                        DownloadEventsDatabase();
                    }

                    Adapter.DisconnectTalker(Adapter.CurrentSettings);
                }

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

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        private MiniDLDownloadedLogRecords DownloadLogBySlave(ModbusSlaves slave, IDeviceOperation ope)
        {
            try
            {
                IDeviceOperation opeRead;

                MiniDLLoggingTypesAttribute attrLoggingType = new MiniDLLoggingTypesAttribute(slave, Adapter.Device);
                opeRead = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                this.PerformOperation(opeRead, attrLoggingType);
                if (opeRead.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(opeRead.ResultDescription);

                MiniDLDownloadedLogRecords downloadedRecords = new MiniDLDownloadedLogRecords(DateTime.Now);

                MiniDLLoggingParametersSlaveAttribute attrParametersInSlave = new MiniDLLoggingParametersSlaveAttribute(slave, Adapter.Device);
                opeRead = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                this.PerformOperation(opeRead, attrParametersInSlave);
                if (opeRead.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(opeRead.ResultDescription);

                if (attrParametersInSlave.Parameters.AnyParameterConfigured())
                {
                    MiniDLLogStoredRecordAttribute storedRecordsInSlave = new MiniDLLogStoredRecordAttribute(slave, Adapter.Device);
                    opeRead = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                    this.PerformOperation(opeRead, storedRecordsInSlave);
                    if (opeRead.Result != DeviceOperationResult.Successful)
                        throw new InvalidOperationException(opeRead.ResultDescription);

                    IsProgressIndeterminate = false;
                    string progressDescriptionMask = ClientResources.GetResourceString("DownloadingSlaveReadingsMask");
                    ushort registryWindow = MiniDLLogRecordAttribute.GetRegistryOffset(attrLoggingType.Value, attrParametersInSlave.Parameters);

                    for (int i = 1; i <= storedRecordsInSlave.Value; i++)
                    {
                        ushort startAddress = (ushort)(1000 + (i - 1) * registryWindow);
                        int maxNumberOfRegistries = startAddress + registryWindow;
                        if (maxNumberOfRegistries > 65000)
                            break;

                        int progressPercentage = (int)(i * 100 / storedRecordsInSlave.Value);
                        string progressDescription = string.Format(progressDescriptionMask, i, storedRecordsInSlave.Value, slave - 2);

                        if (!CanPerform(progressDescription, progressPercentage))
                        {
                            _isCollectingPartialResults = true;
                            break;
                        }

                        MiniDLLogRecordAttribute attrLog = new MiniDLLogRecordAttribute(startAddress, slave, attrLoggingType.Value, attrParametersInSlave.Parameters, this.Adapter.Device);
                        opeRead = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                        this.PerformOperation(opeRead, attrLog);

                        if (opeRead.Result != DeviceOperationResult.Successful)
                            throw new InvalidOperationException(opeRead.ResultDescription);

                        downloadedRecords.Records.Add(attrLog.Value);
                    }

                    ope.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                    return downloadedRecords;
                }
                else
                {
                    //E' un log senza configurazione quindi che non logga
                    //l'operazione terminata senza download ma con stato positivo
                    ope.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
                }

                return new MiniDLDownloadedLogRecords(DateTime.Now);
                /* test download a blocchi
                ushort remainingLogCount = storedRecordsInSlave.Value;
                ushort startAddress = 1000;
                ushort downloadSize = MiniDLLogBlockAttribute.GetDownloadLogSize(startAddress, remainingLogCount, parametersInSlave.Value);
                while (downloadSize > 0)
                {
                    MiniDLLogBlockAttribute attrLog = new MiniDLLogBlockAttribute(startAddress, slave, parametersInSlave.Value, downloadSize);
                    opeRead = CreateTemporarySequence()[DeviceOperationType.DUMMY];
                    this.PerformSingleOperation(opeRead, false, attrLog);

                    log.Add(attrLog.Value);
                    log.AddRange(attrLog.Value);

                    remainingLogCount -= downloadSize;
                    startAddress = (ushort)(startAddress + MiniDLLogBlockAttribute.GetRegistryOffset(downloadSize, parametersInSlave.Value));
                    downloadSize = MiniDLLogBlockAttribute.GetDownloadLogSize(startAddress, remainingLogCount, parametersInSlave.Value);
                }*/
            }
            catch (Exception ex)
            {
                ope.SetResult(DeviceOperationResult.Unsuccessful, true, ex.Message);
                return null;
            }
        }

        private void DownloadAlarmsDatabase()
        {
            IDeviceOperation opeAlarmsDownload = Activity.CurrentSequence.Add(DeviceOperationType.ADB_R);
            try
            {
                List<MiniDLAlarm> downloadedAlarmRecords = new List<MiniDLAlarm>();

                MiniDLAlarmStoredRegistriesCountAttribute attrStoredRegistriesCount = new MiniDLAlarmStoredRegistriesCountAttribute(Adapter.Device);

                IDeviceOperation opeReadStoredRegistries = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                PerformOperation(opeReadStoredRegistries, attrStoredRegistriesCount);
                if (opeReadStoredRegistries.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(opeReadStoredRegistries.ResultDescription);

                IsProgressIndeterminate = false;
                string progressDescriptionMask = ClientResources.GetResourceString("DownloadingAlarmReadingsMask");
                string alarmsDescription = ClientResources.GetResourceString("AlarmsDatabase");

                ushort registriesPerRecord = 13;
                ushort recordCount = (ushort)(attrStoredRegistriesCount.Value / registriesPerRecord);

                for (int i = 1; i <= recordCount; i++)
                {
                    try
                    {
                        ushort startAddress = (ushort)(1000 + (i - 1) * registriesPerRecord);

                        int progressPercentage = (int)(i * 100 / recordCount);
                        string progressDescription = string.Format(progressDescriptionMask, i, recordCount, alarmsDescription);

                        if (!CanPerform(progressDescription, progressPercentage))
                        {
                            _isCollectingPartialResults = true;
                            break;
                        }

                        MiniDLAlarmRecordAttribute attrRecord = new MiniDLAlarmRecordAttribute(startAddress, this.Adapter.Device);
                        IDeviceOperation opeReadRecord = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                        ITaskResult<ModbusFieldBase[]> taskResult = PerformOperation(opeReadRecord, attrRecord);

                        if (opeReadRecord.Result != DeviceOperationResult.Successful)
                        {
                            Exception taskException = GetOperationException(taskResult);
                            if (taskException is MiniDLValueParseException)
                            {
                                _isCollectingPartialResults = true;
                                break;
                            }
                            else
                                throw new InvalidOperationException(opeReadRecord.ResultDescription);
                        }

                        downloadedAlarmRecords.Add(attrRecord.Value);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

                Activity.Device.MiniDL.AlarmsDatabase.SetValue(new MiniDLAlarms(DateTime.Now, downloadedAlarmRecords));
                opeAlarmsDownload.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
            }
            catch (Exception ex)
            {
                opeAlarmsDownload.SetResult(DeviceOperationResult.Unsuccessful, true, ex.Message);
                _isCollectingPartialResults = true;
            }
        }

        private void DownloadEventsDatabase()
        {
            IDeviceOperation opeEventsDownload = this.Activity.CurrentSequence.Add(DeviceOperationType.EDB_R);
            try
            {
                List<MiniDLEvent> downloadEventRecords = new List<MiniDLEvent>();

                MiniDLEventStoredRegistriesCountAttribute attrStoredRegistriesCount = new MiniDLEventStoredRegistriesCountAttribute(this.Adapter.Device);

                IDeviceOperation opeReadStoredRegistries = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                this.PerformOperation(opeReadStoredRegistries, attrStoredRegistriesCount);
                if (opeReadStoredRegistries.Result != DeviceOperationResult.Successful)
                    throw new InvalidOperationException(opeReadStoredRegistries.ResultDescription);

                IsProgressIndeterminate = false;
                string progressDescriptionMask = ClientResources.GetResourceString("DownloadingEventReadingsMask");
                string eventsDescription = ClientResources.GetResourceString("EventsDatabase");

                ushort registriesPerRecord = 13;
                ushort recordCount = (ushort)(attrStoredRegistriesCount.Value / registriesPerRecord);

                for (int i = 1; i <= recordCount; i++)
                {
                    try
                    {
                        ushort startAddress = (ushort)(1000 + (i - 1) * registriesPerRecord);

                        int progressPercentage = (int)(i * 100 / recordCount);
                        string progressDescription = string.Format(progressDescriptionMask, i, recordCount, eventsDescription);

                        if (!CanPerform(progressDescription, progressPercentage))
                        {
                            _isCollectingPartialResults = true;
                            break;
                        }

                        MiniDLEventRecordAttribute attrRecord = new MiniDLEventRecordAttribute(startAddress, Adapter.Device);
                        IDeviceOperation opeReadRecord = CreateTemporarySequence().Add(DeviceOperationType.DUMMY_G);
                        ITaskResult<ModbusFieldBase[]> taskResult = PerformOperation(opeReadRecord, attrRecord);

                        if (opeReadRecord.Result != DeviceOperationResult.Successful)
                        {
                            Exception taskException = GetOperationException(taskResult);
                            if (taskException is MiniDLValueParseException)
                            {
                                _isCollectingPartialResults = true;
                                break;
                            }
                            else
                                throw new InvalidOperationException(opeReadRecord.ResultDescription);
                        }

                        downloadEventRecords.Add(attrRecord.Value);
                    }
                    catch (Exception ex)
                    {
                        throw ex;
                    }
                }

                Activity.Device.MiniDL.EventsDatabase.SetValue(new MiniDLEvents(DateTime.Now, downloadEventRecords));
                opeEventsDownload.SetResult(DeviceOperationResult.Successful, true, ClientResources.GetResourceString("OperationActionSuccessfulDetailInfo"));
            }
            catch (Exception ex)
            {
                opeEventsDownload.SetResult(DeviceOperationResult.Unsuccessful, true, ex.Message);
                _isCollectingPartialResults = true;
            }
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}