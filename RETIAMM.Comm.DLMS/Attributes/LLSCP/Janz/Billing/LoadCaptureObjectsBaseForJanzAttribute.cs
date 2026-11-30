using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Readings;
using RETIAMM.Comm.Dlms.Types.Readings.Janz;
using RETIAMM.Comm.Dlms.Helpers;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public abstract class LoadCaptureObjectsBaseForJanzAttribute : DLMSAttribute<DeviceReadingsSearchCriteria>
    {
        public LoadCaptureObjectsBaseForJanzAttribute(byte[] obis, int classID, int id, bool canRead, DLMSReadMode readMode, DeviceFieldWriteMode writeMode, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParam)
            : base(obis, classID, id, canRead, readMode, writeMode, device, microOpeParam, modelParam)
        {
            
        }

        protected override DLMS.Attribute OnAttributeCreation(byte[] obis, int classID, int id)
        {
            return new DLMS.AttributeAndSelector(obis, classID, id, 0, null);
        }

        public DeviceReadingsSearchResult GetSearchResult { get { return BuildResult(); } }

        protected abstract DeviceReadingsSearchResult BuildResult();

        public override DeviceReadingsSearchCriteria Value { get; protected set; }
    }
}
