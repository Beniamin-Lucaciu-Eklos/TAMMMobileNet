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
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Helpers;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Events
{
    public abstract class EventLogCaptureObjectsBaseForJanzAttribute : DLMSAttribute<DeviceEventsSearchCriteria>
    {
        protected List<DLMSEventLogCaptureObjectsBase> CaptureObjects;
        private DateTime MinDate = new DateTime(2015, 1, 1, 0, 0, 0);

        protected abstract DLMSEventLogCaptureObjectsBase ParseCaptureObject(object[] rawValue);

        public EventLogCaptureObjectsBaseForJanzAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(obis, classID, id, true, DLMSReadMode.Selector, DeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjects = new List<DLMSEventLogCaptureObjectsBase>();
        }

        protected override DLMS.Attribute OnAttributeCreation(byte[] obis, int classID, int id)
        {
            return new DLMS.AttributeAndSelector(obis, classID, id, 0, null);
        }

        protected override void OnAcquireValue(object value)
        {
            object[] records = (object[])value;
            if (records != null && records.Length > 0)
            {
                foreach (object[] record in records)
                {
                    CaptureObjects.Add(ParseCaptureObject(record));
                }
            }
        }

        public override void SetValue(DeviceEventsSearchCriteria value, ValueExceptionBase valueException, bool isExpected)
        {
            if(!value.To.HasValue)
                value.To = DateTime.Today;

            base.SetValue(value, valueException, isExpected);


            if (!Value.From.HasValue || Value.From.Value < MinDate)
                Value.From = MinDate;

            DLMS.AttributeAndSelector attributeAndSelector = (DLMS.AttributeAndSelector)this.TSMAttribute;

            const int selector = 1;
            attributeAndSelector.Selector = selector;

            DLMS.TypedValue parameter = DLMS.TypedValue.CreateStruct(
                                                JanzHelper.ClockTypedValueForSelectiveAccess,
                                                JanzHelper.BuildClockOctetString(Value.From.Value),
                                                JanzHelper.BuildClockOctetString(Value.To.Value),
                                                DLMS.TypedValue.CreateArray());

            attributeAndSelector.Parameter = parameter;
        }

        public override DeviceEventsSearchCriteria Value { get; protected set; }

        public DeviceEventsSearchResult GetSearchResult { get { return BuildResult(); } }

        protected DeviceEventsSearchResult BuildResult()
        {
            DeviceEventsSearchResult searchResult = new DeviceEventsSearchResult();
            searchResult.SearchCriteria.GetValuesFrom(Value);

            if (CaptureObjects != null && CaptureObjects.Count > 0)
            {
                foreach (DLMSEventLogCaptureObjectsBase objects in CaptureObjects)
                {
                    searchResult.Events.Add(objects.ToDeviceEvent());
                }
            }

            return searchResult;
        }
    }
}
