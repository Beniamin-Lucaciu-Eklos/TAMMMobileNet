using RETIAMM.Comm.Modbus;
using RETIAMM.Comm.Modbus.Attributes.FIO;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Common;
using RETIAMM.Common.Apm;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Tasks.Modbus.FIO.MiniDL
{
    public class PingDeviceForMiniDLActivityTask : DeviceActivityTaskBaseForMiniDL<Exception>
    {
        private const int DefaultPingDurationMsecs = 2500;

        public PingDeviceForMiniDLActivityTask(ModbusDeviceAdapter adapter)
            : base(adapter, null)
        {
            IsProgressIndeterminate = true;
        }

        protected override void OnStartTask(IAsyncResult<Exception> asyncResult)
        {
            try
            {
                if (!CanPerform(ClientResources.GetResourceString("StartCommunication"), 0))
                    throw new TaskCanceledException();

                var physicalSettings = new PhysicalConnectionSettings(() => ModbusDeviceAdapter.DefaultBaudRate, () => ModbusDeviceAdapter.DefaultStopBits, () => ModbusDeviceAdapter.DefaultHandshake);
                Adapter.CurrentSettings = new ModbusSettings(Adapter.Device, ModbusDeviceAdapter.DefaultModbusMode,
                                                                ModbusDeviceAdapter.DefaultTimeout, ModbusDeviceAdapter.DefaultRetries,
                                                                physicalSettings, Adapter.Device.Keys.KEYT, ModbusSlaves.Slave1,
                                                                () => Adapter.Device.Model.KeepConnectionOpened,
                                                                () => Adapter.Device.Model.KeepPhysicalLayerOpened);

                FIOModbusSerialNumberAttribute serialNumber = new FIOModbusSerialNumberAttribute(Adapter.Device);

                if (!RETIAMMDebug.DEBUG_COMM_DEMO)
                {
                    Adapter.ConnectTalker(DefaultPingDurationMsecs);

                    ITaskResult<ModbusFieldBase[]> identifyResult = Adapter.Talker.Read(Adapter.CurrentSettings, Adapter.Device, (ModbusFieldBase)serialNumber);
                    if (identifyResult.Outcome[0].HasValueException)
                        throw new NoDeviceDetectedException(identifyResult.Outcome[0].ValueException);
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

        protected override void PreparePendingOperations()
        {
            throw new NotImplementedException();
        }

        protected override Exception DefaultResult { get { return null; } }
    }
}