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
    public class DataOfBillingPeriod1CaptureObjectsForJanzAttribute : LoadCaptureObjectsBaseForJanzAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.MONTHLY_LOAD_PROFILE };

        protected List<DLMSDataOfBillingPeriod1CaptureObjectsForJanz> CaptureObjects;
        private DateTime MinDate = new DateTime(2015, 1, 1, 0, 0, 0);

        public DataOfBillingPeriod1CaptureObjectsForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 98, 1, 1, 255 }, 7, 2, true, DLMSReadMode.Selector, DeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjects = new List<DLMSDataOfBillingPeriod1CaptureObjectsForJanz>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DataOfBillingPeriod1CaptureObjectsForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(DeviceReadingsSearchCriteria value, ValueExceptionBase valueException, bool isExpected)
        {
            if (!value.To.HasValue)
                value.To = DateTime.Today;

            value.To = new DateTime(value.To.Value.Year, value.To.Value.Month, value.To.Value.Day, 23, 59, 59);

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


        protected override void OnAcquireValue(object value)
        {
            object[] records = (object[])value;
            if (records != null && records.Length > 0)
            {
                foreach (object[] record in records)
                {
                    CaptureObjects.Add(new DLMSDataOfBillingPeriod1CaptureObjectsForJanz(record));
                }
            }
        }

        protected override DeviceReadingsSearchResult BuildResult()
        {
            DeviceReadingsSearchResult searchResult = new DeviceReadingsSearchResult();
            searchResult.SearchCriteria.GetValuesFrom(Value);

            if (CaptureObjects != null && CaptureObjects.Count > 0)
            {
                foreach (DLMSDataOfBillingPeriod1CaptureObjectsForJanz objects in CaptureObjects)
                {
                    searchResult.Readings.Add(objects.ToDeviceReading());
                }
            }

            return searchResult;
        }
    }
}
