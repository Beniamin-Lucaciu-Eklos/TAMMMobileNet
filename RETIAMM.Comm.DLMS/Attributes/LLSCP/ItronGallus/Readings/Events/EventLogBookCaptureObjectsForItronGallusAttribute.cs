using RETIAMM.Comm.Dlms.Types.Readings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.Readings.Events;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Readings.Events
{
    public class EventLogBookCaptureObjectsForItronGallusAttribute : DLMSAttribute<DLMSItronGallusEventLogbookCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.EVENT_LOGBOOK };

        public EventLogBookCaptureObjectsForItronGallusAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 0, 255 }, 7, 2, true, DLMSReadMode.Selector, DeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            this.Value = new DLMSItronGallusEventLogbookCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EventLogBookCaptureObjectsForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMS.Attribute OnAttributeCreation(byte[] obis, int classID, int id)
        {
            return new DLMS.AttributeAndSelector(obis, classID, id, 0, null);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value.SetResultCaptureObjects((object[])value);
        }

        public override void SetValue(DLMSItronGallusEventLogbookCaptureObjectSearch value, ValueExceptionBase valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            DLMS.AttributeAndSelector attributeAndSelector = (DLMS.AttributeAndSelector)this.TSMAttribute;

            const int selector = 1;
            attributeAndSelector.Selector = selector;

            DLMS.TypedValue eventLogBookCounterDef = DLMS.TypedValue.CreateStruct(
                                                            DLMS.TypedValue.CreateSimple((ushort)1),
                                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)96, (byte)15, (byte)2, (byte)255 }),
                                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                                            DLMS.TypedValue.CreateSimple((ushort)0));

            DLMS.TypedValue unixTimeDef = DLMS.TypedValue.CreateStruct(
                                            DLMS.TypedValue.CreateSimple((ushort)1),
                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                            DLMS.TypedValue.CreateSimple((ushort)0));

            DLMS.TypedValue eventCodeDef = DLMS.TypedValue.CreateStruct(
                                            DLMS.TypedValue.CreateSimple((ushort)1),
                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)96, (byte)11, (byte)2, (byte)255 }),
                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                            DLMS.TypedValue.CreateSimple((ushort)0));

            DLMS.TypedValue parameter = DLMS.TypedValue.CreateStruct(
                                            eventLogBookCounterDef,
                                            DLMS.TypedValue.CreateSimple(this.Value.FromIndex),
                                            DLMS.TypedValue.CreateSimple(this.Value.ToIndex),
                                            DLMS.TypedValue.CreateArray());

            attributeAndSelector.Parameter = parameter;
        }

        public override DLMSItronGallusEventLogbookCaptureObjectSearch Value { get; protected set; }
    }
}
