using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using System.Globalization;

namespace RETIAMM.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLEnterMaintenanceStatusMethod : MiniDLDeviceStatusMethod
    {
        public MiniDLEnterMaintenanceStatusMethod(IDevice device)
            : base(device)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLEnterMaintenanceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForWriting.Status.SetValue(DeviceStatus.Maintenance);
            base.SetValue(valuesForReading, valuesForWriting);
        }
    }
}
