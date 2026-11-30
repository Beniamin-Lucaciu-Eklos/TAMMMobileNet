using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Modbus.Types.FIO.MiniDL;
using System.Globalization;

namespace RETIAMM.Comm.Modbus.Methods.FIO.MiniDL
{
    public class MiniDLBatteryChangeMethod : MiniDLMasterCommandMethod
    {
        public MiniDLBatteryChangeMethod(IDevice device)
            : base(device)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MiniDLBatteryChangeMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            BatteryChangeSettings settings = valuesForWriting.BatteryChangeSettings.Value;

            if(settings.ContainsKey(Batteries.M1) && settings[Batteries.M1].Authorization)
                SetValue((ushort)MiniDLCommandValues.EVCDBatteryChange);
            else if (settings.ContainsKey(Batteries.M4) && settings[Batteries.M4].Authorization)
            {
                if(settings[Batteries.M4].BatteryType==BatteryTypes.Single)
                    SetValue((ushort)MiniDLCommandValues.ModemBatteryChange1);
                else
                    SetValue((ushort)MiniDLCommandValues.ModemBatteryChange2);
            }
            else
                throw new ArgumentException("BatteryChange settings not specified");
        }
    }
}