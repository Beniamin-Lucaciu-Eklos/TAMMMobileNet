using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSSamgas.Readings.Events
{
    public class PM1LogBookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute : DLMSAttribute<List<PM1LogBookCaptureObjects>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_LOGBOOK;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_LOGBOOK_SAMGAS_WITH_ACCESS_PARAMETER };

        public PM1LogBookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 6, 255 }, 7, 2, true, DLMSReadMode.Selector, DeviceFieldWriteMode.None, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new List<PM1LogBookCaptureObjects>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1LogBookCaptureObjectsForUniTSSamgas169WithAccessParameterAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override DLMS.Attribute OnAttributeCreation(byte[] obis, int classID, int id)
        {
            return new DLMS.AttributeAndSelector(obis, classID, id, 0, null);
        }

        protected override void OnAcquireValue(object value)
        {
            Value.Clear();

            foreach (object[] arrayElement in (object[])value)
            {
                PM1LogBookCaptureObjects capture = new PM1LogBookCaptureObjects(arrayElement);
                this.Value.Add(capture);
            }
        }

        public override void SetValue(List<PM1LogBookCaptureObjects> value, ValueExceptionBase valueException, bool isExpected)
        {
            base.SetValue(value, valueException, isExpected);

            DLMS.AttributeAndSelector attributeAndSelector = (DLMS.AttributeAndSelector)this.TSMAttribute;

            /*
            const int selector = 1;
            attributeAndSelector.Selector = selector;


            DLMS.TypedValue parameter = DLMS.TypedValue.CreateStruct(
                                            DLMS.TypedValue.CreateSimple((UInt32)1),
                                            DLMS.TypedValue.CreateSimple((UInt32)1),
                                            DLMS.TypedValue.CreateSimple((UInt16)1),
                                            DLMS.TypedValue.CreateSimple((UInt16)1));

            attributeAndSelector.Parameter = parameter;*/

            const int selector = 1;
            attributeAndSelector.Selector = selector;

            /*
            DLMS.TypedValue eventCounterDef = DLMS.TypedValue.CreateStruct(
                                                            DLMS.TypedValue.CreateSimple((ushort)1),
                                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)96, (byte)15, (byte)3, (byte)255 }),
                                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                                            DLMS.TypedValue.CreateSimple((ushort)0));
                                                            
             DLMS.TypedValue parameter = DLMS.TypedValue.CreateStruct(
                                                unixTimeDef,
                                                DLMS.TypedValue.CreateSimple((ushort)0),
                                                DLMS.TypedValue.CreateSimple((ushort)ushort.MaxValue),
                                                DLMS.TypedValue.CreateArray());
             
             
             */

            DLMS.TypedValue unixTimeDef = DLMS.TypedValue.CreateStruct(
                                            DLMS.TypedValue.CreateSimple((ushort)1),
                                            DLMS.TypedValue.CreateOctectString(new byte[] { (byte)0, (byte)0, (byte)1, (byte)1, (byte)0, (byte)255 }),
                                            DLMS.TypedValue.CreateSimple((sbyte)2),
                                            DLMS.TypedValue.CreateSimple((ushort)0));

            DLMS.TypedValue parameter = DLMS.TypedValue.CreateStruct(
                                           unixTimeDef,
                                           DLMS.TypedValue.CreateSimple((uint)0),
                                           DLMS.TypedValue.CreateSimple((uint)DateTime.Now.ToUnixSeconds()),
                                           DLMS.TypedValue.CreateArray());

            

            attributeAndSelector.Parameter = parameter;
        }


        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //EX999            return value != null ? string.Format(ClientResources.GetResourceString("PM1LogBookResultMask"), DLMSSystemTitle.ToLDN(value.PeerMacAddress), value.ReceivedRSSI.PowerdBm, value.PhyTransmittingERPower.PowerdBm) : string.Empty;
            return null;
        }

        public override List<PM1LogBookCaptureObjects> Value { get; protected set; }
    }
}