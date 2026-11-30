using RETIAMM.Comm.Dlms;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Gateway;
using RETIAMM.Comm.Tasks.Dlms.UniTS.Meter;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace RETIAMM.Comm.Tasks.Dlms.Readings
{
    public abstract class DLMSHistoricalDataDownloadActivityTask : DeviceActivityTaskBaseForDlms<Exception>
    {
        public DLMSHistoricalDataDownloadActivityTask(DLMSDeviceAdapter adapter, IDeviceActivity activity)
            : base(adapter, activity)
        {
        }

        public static DLMSHistoricalDataDownloadActivityTask Create(DLMSDeviceAdapter adapter, IDeviceActivity activity)
        {
            if (adapter.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_METER_DLMS_UNITS))
                return new HistoricalDataDownloadForMeterDLMSUniTSActivityTask(adapter, activity);

            else if (adapter.Device.Model.Supports(SequenceModelParam.SEQUENCE_HISTORICAL_DATA_DOWNLOAD_GATEWAY_DLMS_UNITS))
                return new HistoricalDataDownloadForGatewayDLMSUniTSActivityTask(adapter, activity);

            else
                throw new NotImplementedException("Historical Data Download Sequence");
        }

        protected override Exception DefaultResult { get { return new InvalidOperationException(); } }
    }
}
