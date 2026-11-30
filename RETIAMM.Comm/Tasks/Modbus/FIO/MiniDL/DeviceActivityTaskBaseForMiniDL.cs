using RETIAMM.Common.Extensions;
using RETIAMM.Common.Apm;
using RETIAMM.Common.WorkOrder;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using ClientResources = RETIAMM.Resources.ResourcesHelper;
using RETIAMM.Common.Comm.Layers;
using RETIAMM.Contracts;
using RETIAMM.Comm.Modbus.Layers;
using RETIAMM.Comm.Modbus;

namespace RETIAMM.Comm.Tasks.Modbus.FIO.MiniDL
{
    public abstract class DeviceActivityTaskBaseForMiniDL<TResult> : DeviceActivityTaskBaseForFIO<TResult>
    {
        public DeviceActivityTaskBaseForMiniDL(ModbusDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        protected void PerformCommunicationTestOperation()
        {
            IDeviceOperation opeCommTest = Activity.CurrentSequence.Add(DeviceOperationType.TCO_A);
            OnProgressChanged(opeCommTest.Description, 100);
            ITaskResult<ModbusFieldBase[]> taskResult = PerformOperation(opeCommTest);
        }
    }
}