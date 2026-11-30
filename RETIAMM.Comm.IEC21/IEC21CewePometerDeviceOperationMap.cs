using RETIAMM.Comm.IEC21.Attributes.Cewe.General;
using RETIAMM.Comm.IEC21.Attributes.Metersit.Clock;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21
{
    public class IEC21CewePometerDeviceOperationMap : DeviceOperationMap
    {
        private static readonly Lazy<IEC21CewePometerDeviceOperationMap> _map = new Lazy<IEC21CewePometerDeviceOperationMap>(() => new IEC21CewePometerDeviceOperationMap());

        public static IEC21CewePometerDeviceOperationMap Instance { get { return _map.Value; } }

        private IEC21CewePometerDeviceOperationMap()
        {
            AddModelOpeParams(DeviceOperationType.SRN_G, IEC21CeweSRNAttribute.CreateInfo());

            AddModelOpeParams(DeviceOperationType.CLO_G, IEC21CeweClockAttribute.CreateInfo());
            AddModelOpeParams(DeviceOperationType.CLO_S, IEC21CeweClockAttribute.CreateInfo());
        }
    }
}
