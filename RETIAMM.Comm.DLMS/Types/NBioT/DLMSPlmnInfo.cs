using RETIAMM.Contracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Types.NBioT
{
    public class DLMSPlmnInfo
    {
        public UInt32 Plmn { get; set; }

        public string PDP { get; set; }

        public UInt16 Earfcn { get; set; }

        public Byte EDRx { get; set; }

        public UInt16 T3412 { get; set; }

        public UInt16 T3324 { get; set; }

        public Byte Ptw { get; set; }

        public Byte EnergyStrategy { get; set; }

        public bool IsPlmnQualityValid
        {
            get
            {
                return this.Plmn == 0 || (20201 < this.Plmn && Plmn < 732123);
            }
        }

        private static object[] _originalRawValue;
        private static object[] _changeRawValue = new object[8];

        private DLMSPlmnInfo(object rawValue)
        {
            _originalRawValue = (object[])rawValue;
        }

        public static DLMSPlmnInfo FromRawValue(object rawValue)
        {
            DLMSPlmnInfo value = new DLMSPlmnInfo(rawValue);
            value.Plmn = (UInt32)_originalRawValue[0];
            value.PDP = _originalRawValue[1].ToString();
            value.Earfcn = (UInt16)_originalRawValue[2];
            value.EDRx = (Byte)_originalRawValue[3];
            value.T3412 = (UInt16)_originalRawValue[4];
            value.T3324 = (UInt16)_originalRawValue[5];
            value.Ptw = (Byte)_originalRawValue[6];
            value.EnergyStrategy = (Byte)_originalRawValue[7];

            return value;
        }

        public static DLMSPlmnInfo ToNewRawValue(UInt32 plmn)
        {
            _changeRawValue[0] = (UInt32)plmn;
            _changeRawValue[1] = _originalRawValue[1].ToString();
            _changeRawValue[2] = (ushort)_originalRawValue[2];
            _changeRawValue[3] = (byte)_originalRawValue[3];
            _changeRawValue[4] = (ushort)_originalRawValue[4];
            _changeRawValue[5] = (ushort)_originalRawValue[5];
            _changeRawValue[6] = (byte)_originalRawValue[6];
            _changeRawValue[7] = (byte)_originalRawValue[7];

            return new DLMSPlmnInfo(_changeRawValue);

        }

        public TSM.DLMS.TypedValue ToDLMSStructure()
        {
            object[] rawValue = _originalRawValue;

            return TSM.DLMS.TypedValue.CreateStruct(
                    TSM.DLMS.TypedValue.CreateSimple((uint)rawValue[0]),
                    TSM.DLMS.TypedValue.CreateVisibleString(rawValue[1].ToString()),
                    TSM.DLMS.TypedValue.CreateSimple((ushort)rawValue[2]),
                    TSM.DLMS.TypedValue.CreateEnum((byte)rawValue[3]),
                    TSM.DLMS.TypedValue.CreateSimple((ushort)rawValue[4]),
                    TSM.DLMS.TypedValue.CreateSimple((ushort)rawValue[5]),
                    TSM.DLMS.TypedValue.CreateEnum((byte)rawValue[6]),
                    TSM.DLMS.TypedValue.CreateEnum((byte)rawValue[7]));
        }

        public object ToRawValue()
        {
            object[] rawDataParts = (object[])_originalRawValue;
            return _originalRawValue;
        }

        public ValueExceptionBase PlmnQualityException { get { return CriticalValueException.CreateOrNull(!this.IsPlmnQualityValid, this.GetPlmnQualityDescription()); } }

        public string GetPlmnQualityDescription()
        {
            string plmnQualityDescription = string.Empty;

            if (Plmn == 0)
                plmnQualityDescription = "Lettura automatica dalla SIM"; // CommResources.SignalLess113;
            else if (20201 < Plmn && Plmn < 732123)
                plmnQualityDescription = "Impostazione dall'utente";
            return plmnQualityDescription;
        }

    }
}


