using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;
using RETIAMM.Comm.Dlms.Types.Readings.Enrolling;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms.Attributes.DlmsBase.Readings.Enrolling
{
    public abstract class EnrollingCaptureObjectsBaseAttribute<T, TCapture> : DLMSAttribute<T>
        where T : DLMSEnrollingDetectedListCaptureObjectsSearch<TCapture>, new()
        where TCapture : EnrollingCaptureObjects, new()
    {
        public EnrollingCaptureObjectsBaseAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, true, DLMSReadMode.Selector, DeviceFieldWriteMode.None, device, microOpeParam, modelParams)
        {
            this.Value = new T();
        }

        protected override DLMS.Attribute OnAttributeCreation(byte[] obis, int classID, int id)
        {
            return new DLMS.AttributeAndSelector(obis, classID, id, 0, null);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value.SetResultCaptureObjects((object[])value);
        }

        public override void SetValue(T value, ValueExceptionBase valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            DLMS.AttributeAndSelector attributeAndSelector = (DLMS.AttributeAndSelector)this.TSMAttribute;

            const int selector = 1;
            attributeAndSelector.Selector = selector;

            DLMS.TypedValue unixTimeDef = DLMS.TypedValue.CreateStruct(
                                            DLMS.TypedValue.CreateSimple((ushort)1),
                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                            DLMS.TypedValue.CreateSimple((ushort)0));

            DLMS.TypedValue parameter = DLMS.TypedValue.CreateStruct(
                                            unixTimeDef,
                                            DLMS.TypedValue.CreateSimple(this.Value.FromIndex),
                                            DLMS.TypedValue.CreateSimple(this.Value.ToIndex),
                                            DLMS.TypedValue.CreateArray());

            attributeAndSelector.Parameter = parameter;
        }

        public override T Value { get; protected set; }
    }
}