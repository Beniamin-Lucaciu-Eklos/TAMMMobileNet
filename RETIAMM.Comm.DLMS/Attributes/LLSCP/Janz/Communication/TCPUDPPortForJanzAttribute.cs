using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.LLSCP.Janz.Billing
{
    public class TcpUdpPortForJanzAttribute : DLMSUShortAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.INTERNAL_PORT };

        public TcpUdpPortForJanzAttribute(IDevice device)
            : base(new byte[] { 0, 0, 25, 0, 0, 255 }, 41, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(TcpUdpPortForJanzAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.InternalPort.SetValue(Value.ToString(CultureInfo.InvariantCulture), ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.InternalPort.Invalidate(exInvalidate);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            ushort newValue = Convert.ToUInt16(valuesForWriting.InternalPort.Value, CultureInfo.InvariantCulture);
            SetValue(newValue);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.InternalPort.SetValue(valuesForWriting.InternalPort.Value, valuesForWriting.InternalPort.ValueException);
        }
    }
}