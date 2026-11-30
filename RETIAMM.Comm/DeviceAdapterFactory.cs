using RETIAMM.Comm.Ctr;
using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Enigma;
using RETIAMM.Comm.IEC21;
using RETIAMM.Comm.Modbus;
using RETIAMM.Common;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Services;
using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm
{
    public static class DeviceAdapterFactory
    {
        private static string _workingFolder;
        public static string WorkingFolder
        {
            get { return _workingFolder; }
            set
            {
                _workingFolder = value;
                Ctr.CtrDeviceAdapter.WorkingFolder = _workingFolder;
            }
        }

        public static IDeviceAdapter Create(IDevice device,
                                            IPhysicalConnectionCreator physicalConnectionCreator,
                                            IAMMServiceProxy svcAMM)
        {
            switch (device.Model.Protocol)
            {
                case PROTValues.DLMS:
                    return new DLMSDeviceAdapter(device, physicalConnectionCreator, svcAMM);

                case PROTValues.MODBUS:
                    return new ModbusDeviceAdapter(device, physicalConnectionCreator, svcAMM);

                case PROTValues.CTR:
                    return new CtrDeviceAdapter(device, physicalConnectionCreator, svcAMM);

                case PROTValues.IEC21:
                    return new IEC21DeviceAdapter(device, physicalConnectionCreator, svcAMM);

                case PROTValues.ENIGMA:
                    return new EnigmaDeviceAdapter(device, physicalConnectionCreator, svcAMM);

                default:
                    throw new NotImplementedException("Not implemented protocol: " + device.Model.Protocol.ToString());
            }
        }

        public static T Unbox<T>(IDeviceAdapter adapter) where T : IDeviceAdapter
        {
            try
            {
                return (T)adapter;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw ex;
            }
        }
    }
}
