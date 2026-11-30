using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public class IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute : IEC21MetersitVolumeAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VE };        

        public IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute(IDevice device) 
            : base(2005, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitCurrentIndexOfConvertedVolumeUnderAlarmAttribute), SupportedModelParams);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.VE.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.VE.SetValue(Value, ValueException);
            valuesForReading.VE.UnitMeasure = _unitMeasure;
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.VE.Invalidate(exInvalidate);
        }
    }
}