using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PP3CellInfoForUniTSAttribute : DLMSAttribute<DLMSCellInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.GSM_SIGNAL_DBM;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GSM_SIGNAL_DBM };

        public PP3CellInfoForUniTSAttribute(IDevice device)
            : this(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PP3CellInfoForUniTSAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam SupportedMicroOpeParam, ModelParam[] SupportedModelParams)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3CellInfoForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSCellInfo cellInfo = new DLMSCellInfo();

            object[] cellInfoStructure = (object[])value;
            cellInfo.CellID = Convert.ToUInt32(cellInfoStructure[0]);
            cellInfo.LocationID = Convert.ToUInt16(cellInfoStructure[1]);
            cellInfo.SignalQuality = Convert.ToByte(cellInfoStructure[2]);
            cellInfo.Ber = Convert.ToByte(cellInfoStructure[3]);

            this.Value = cellInfo;
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            ValueExceptionBase SignalQualityException = null;
            string dbmDescription = null;

            if (Value != null)
            {
                SignalQualityException = ValueException ?? Value.SignalQualityException;

                dbmDescription = SignalQualityException == null ? Value.GetSignalQualityDbmDescription() : null;
            }

            valuesForReading.PP3CellInfo.SetValue(dbmDescription, SignalQualityException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.PP3CellInfo.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.PP3CellInfo.Value;
        }

        public override DLMSCellInfo Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }
}