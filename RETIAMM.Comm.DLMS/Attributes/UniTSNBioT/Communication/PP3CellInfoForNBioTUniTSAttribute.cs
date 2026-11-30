using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public class PP3CellInfoForNBIoTUniTSAttribute : PP3CellInfoForUniTSAttribute
    {
        protected static readonly new ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GSM_NBIoT_SIGNAL_DBM };

        public PP3CellInfoForNBIoTUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 6, 0, 255 }, 47, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static new DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PP3CellInfoForNBIoTUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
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
    }
}

