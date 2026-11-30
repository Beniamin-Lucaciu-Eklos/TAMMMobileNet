using RETIAMM.Common;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.BL.Devices
{
    public class DataReadingsDB
    {
        public DataReadingsDB()
        {

        }

        public void SaveDeviceEvents(IDeviceIdentity identity, DeviceEventsSearchResult eventsSearchResult)
        {
            try
            {
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }

        public void SaveDeviceReadings(IDeviceIdentity identity, DeviceReadingsSearchResult dailyEnergySearchResult)
        {
            try
            {
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
        }
    }
}
