using RETIAMM.Contracts.Comm.Layers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Contracts.Devices
{
    public interface IKnownDeviceModels
    {
        IDeviceModel GetUndefinedDeviceModel();
        IDeviceModel GetKnownDeviceModel(string modelNameDBValue);
        IDeviceModel GetKnownDeviceModel(DeviceModelNames modelName);
        List<IDeviceModel> GetKnownDeviceModels(string manufacturer, string type, CommunicationProfile commProfile);
        IDeviceModel Find(DeviceModelNames modelName);
        List<IDeviceModel> FilterBy(string manufacturer, string type, CommunicationProfile commProfile);
    }
}
