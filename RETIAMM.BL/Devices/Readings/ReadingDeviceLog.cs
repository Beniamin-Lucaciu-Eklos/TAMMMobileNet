using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace RETIAMM.BL.Devices.Readings
{
    public class ReadingDeviceLog
    {
        public const string LocalTimeFormat = "yyyy/MM/dd hh:mm";
        public const string ColumnSeparator = " | ";

        public ReadingDeviceLog(DeviceReading deviceReading)
        {
            DeviceReading = deviceReading;

            Initialize();
        }

        private void Initialize()
        {
            StringBuilder sb = new StringBuilder();
            foreach (var itemData in DeviceReading.Data)
            {
                string itemDataDescription = string.Format("({0}) {1} {2} {3} [{4}] {5}",
                    itemData.Representation,
                    Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(itemData.Kind),
                    itemData.Tariff != DeviceReadingTariff.All ? itemData.Tariff.ToString() : null,
                    itemData.Value,
                    itemData.UnitMeasure,
                    itemData.Timestamp != null 
                                ? string.Format("{0} {1}", ResourcesHelper.FindResourceString("UpTo"), 
                                                            itemData.Timestamp.Value.ToString(LocalTimeFormat, Thread.CurrentThread.CurrentUICulture)) 
                                : null);

                sb.AppendWithSeparator(itemDataDescription.Trim(), ColumnSeparator);
            }

            Description = sb.ToString();

            LocalTime = DeviceReading.Timestamp;
            LocalTimeDescription = string.Format("{0} ({1})",
                                                    LocalTime.ToString(LocalTimeFormat, Thread.CurrentThread.CurrentUICulture),
                                                    DeviceReading.Validity);
        }

        public DeviceReading DeviceReading { get; protected set; }

        public DateTime LocalTime { get; protected set; }

        public string Description { get; protected set; }

        public string LocalTimeDescription { get; protected set; }

        public DateTime GetDisplayDateTime()
        {
            return LocalTime;
        }
    }
}
