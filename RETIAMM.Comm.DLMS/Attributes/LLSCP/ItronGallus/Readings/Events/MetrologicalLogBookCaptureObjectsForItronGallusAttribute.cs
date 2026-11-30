using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Types.Readings.Events.ItronGallus;
using RETIAMM.Comm.Dlms.Types.Readings.Events;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Readings.Events
{
    public class MetrologicalLogBookCaptureObjectsForItronGallusAttribute : DLMSAttribute<DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.METROLOGICAL_LOGBOOK };

        public MetrologicalLogBookCaptureObjectsForItronGallusAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 1, 255 }, 7, 2, true, DLMSReadMode.Selector, DeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            this.Value = new DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(MetrologicalLogBookCaptureObjectsForItronGallusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMS.Attribute OnAttributeCreation(byte[] obis, int classID, int id)
        {
            return new DLMS.AttributeAndSelector(obis, classID, id, 0, null);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value.SetResultCaptureObjects((object[])value);
        }

        public override void SetValue(DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch value, ValueExceptionBase valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            DLMS.AttributeAndSelector attributeAndSelector = (DLMS.AttributeAndSelector)this.TSMAttribute;

            const int selector = 1;
            attributeAndSelector.Selector = selector;

            DLMS.TypedValue metrologicalEventCounterDef = DLMS.TypedValue.CreateStruct(
                                                            DLMS.TypedValue.CreateSimple((ushort)1),
                                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)96, (byte)15, (byte)1, (byte)255 }),
                                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                                            DLMS.TypedValue.CreateSimple((ushort)0));

            DLMS.TypedValue parameter = DLMS.TypedValue.CreateStruct(
                                                metrologicalEventCounterDef,
                                                DLMS.TypedValue.CreateSimple(this.Value.FromIndex),
                                                DLMS.TypedValue.CreateSimple(this.Value.ToIndex),
                                                DLMS.TypedValue.CreateArray());

            attributeAndSelector.Parameter = parameter;
        }

        public override DLMSItronGallusMetrologicalEventLogbookCaptureObjectSearch Value { get; protected set; }
        
    }
}
