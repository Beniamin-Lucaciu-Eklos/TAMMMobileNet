using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class CurrentTemperatureForUniTSAttribute : DLMSUIntAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.T };

        public CurrentTemperatureForUniTSAttribute(IDevice device)
            : this(new byte[] { 7, 0, 41, 0, 0, 255 }, 3, 2, device)
        {
        }

        public CurrentTemperatureForUniTSAttribute(byte[] obis, int classID, int id, IDevice device)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CurrentTemperatureForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentTemp.SetValue(Value * 0.01d - 273.15, ValueException);
            valuesForReading.CurrentTemp.UnitMeasure = UnitMeasures.Temperature_C;
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.CurrentTemp.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.CurrentTemp.ValueToString(false);
            return descriptiveValue;
        }
    }
}