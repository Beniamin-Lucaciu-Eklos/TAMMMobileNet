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
    public class CommunicationManagementForMiniDLActivityTask : DeviceActivityTaskBaseForMiniDL<Exception>
    {
        public CommunicationManagementForMiniDLActivityTask(ModbusDeviceAdapter adapter, IDeviceActivity activity)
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
            IDeviceValues valuesForWriting = Activity.ValuesForWriting;
            IDevice device = Activity.Device;

            PreparePendingOperation(DeviceOperationType.CAL_S, valuesForWriting.AwakeningTime1.Value.PackTimeHHmm() != device.AwakeningTime1.Value.PackTimeHHmm());

            PreparePendingOperation(DeviceOperationType.RCS_S, valuesForWriting.MiniDL.RetryStrategy.Value != device.MiniDL.RetryStrategy.Value
                                                                || valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value != device.MiniDL.PeriodicStrategyDelayBetweenCallsMinutes.Value
                                                                || valuesForWriting.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value != device.MiniDL.PeriodicStrategyDelayBetweenCallRetriesSeconds.Value
                                                                || valuesForWriting.MiniDL.PeriodicStrategyNumberOfCallRetries.Value != device.MiniDL.PeriodicStrategyNumberOfCallRetries.Value);

            valuesForWriting.SACCommunicationEnabled.SetValue(true);
            PreparePendingOperation(DeviceOperationType.CAS_S, valuesForWriting.SACCommunicationEnabled.Value != device.SACCommunicationEnabled.Value);            

            PreparePendingOperation(DeviceOperationType.APN_S, valuesForWriting.Apn.Value != device.Apn.Value);

            PreparePendingOperation(DeviceOperationType.PIN_S, valuesForWriting.SimPin.Value != device.SimPin.Value);
            PreparePendingOperation(DeviceOperationType.TEL_S, valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber.Value);

            PreparePendingOperation(DeviceOperationType.ICC_S, valuesForWriting.ICCID.Value != device.ICCID.Value);

            
            PreparePendingOperation(DeviceOperationType.PPP_S, valuesForWriting.Username.Value != device.Username.Value
                                                                || valuesForWriting.Password.Value != device.Password.Value);

            PreparePendingOperation(DeviceOperationType.TEL_S, valuesForWriting.SimTelephoneNumber.Value != device.SimTelephoneNumber.Value);

            PreparePendingOperation(DeviceOperationType.DES_S, valuesForWriting.MiniDL.AddressTypeSet1.Value != device.MiniDL.AddressTypeSet1.Value
                                                            || valuesForWriting.MiniDL.AddressSet1.Value != device.MiniDL.AddressSet1.Value
                                                            || valuesForWriting.MiniDL.AddressTypeSet2.Value != device.MiniDL.AddressTypeSet2.Value
                                                            || valuesForWriting.MiniDL.AddressSet2.Value != device.MiniDL.AddressSet2.Value
                                                            || valuesForWriting.MiniDL.AddressTypeSet3.Value != device.MiniDL.AddressTypeSet3.Value
                                                            || valuesForWriting.MiniDL.AddressSet3.Value != device.MiniDL.AddressSet3.Value
                                                            || valuesForWriting.MiniDL.AddressTypeSet4.Value != device.MiniDL.AddressTypeSet4.Value
                                                            || valuesForWriting.MiniDL.AddressSet4.Value != device.MiniDL.AddressSet4.Value);
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}