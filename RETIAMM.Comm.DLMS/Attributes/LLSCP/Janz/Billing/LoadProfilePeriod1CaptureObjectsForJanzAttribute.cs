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
    public class LoadProfilePeriod1CaptureObjectsForJanzAttribute : LoadCaptureObjectsBaseForJanzAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.TRACE_LOAD_PROFILE };

        protected List<DLMSLoadProfileCaptureObjectsForJanz> CaptureObjects;
        private DateTime MinDate = DateTime.Now;

        private DeviceReadingSamplingKind? SamplingKind;
        private uint? SamplingPeriod;

        public LoadProfilePeriod1CaptureObjectsForJanzAttribute(IDevice device)
            : base(new byte[] { 1, 0, 99, 1, 0, 255 }, 7, 2, true, DLMSReadMode.Selector, DeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            CaptureObjects = new List<DLMSLoadProfileCaptureObjectsForJanz>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LoadProfilePeriod1CaptureObjectsForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override void SetValue(DeviceReadingsSearchCriteria value, ValueExceptionBase valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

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

        public void SetSamplingParameters(DeviceReadingSamplingKind samplingKind, uint? samplingPeriod)
        {
            SamplingKind = samplingKind;
            SamplingPeriod = samplingPeriod;
        }


        protected override void OnAcquireValue(object value)
        {
            DeviceReadingSamplingKind samplingKind = SamplingKind.HasValue
                ? SamplingKind.Value
                : DeviceReadingSamplingKind.QHourly;

            object[] records = (object[])value;
            if (records != null && records.Length > 0)
            {
                foreach (object[] record in records)
                {
                    CaptureObjects.Add(new DLMSLoadProfileCaptureObjectsForJanz(record, samplingKind, SamplingPeriod));
                }
            }
        }

        protected override DeviceReadingsSearchResult BuildResult()
        {
            DeviceReadingsSearchResult searchResult = new DeviceReadingsSearchResult();
            searchResult.SearchCriteria.GetValuesFrom(Value);

            if (CaptureObjects != null && CaptureObjects.Count > 0)
            {
                foreach (DLMSLoadProfileCaptureObjectsForJanz objects in CaptureObjects)
                {
                    searchResult.Readings.Add(objects.ToDeviceReading());
                }
            }

            return searchResult;
        }
    }
}
