using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Firmware;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Firmware
{
    public class ActivePackageForUniTSMenowattGatewayAttribute : FirmwareVersionAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_NM;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_NM_MENOWATT_GATEWAY };

        public ActivePackageForUniTSMenowattGatewayAttribute(IDevice device)
            : base(new byte[] { 0, 0, 0, 2, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActivePackageForUniTSMenowattGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            byte[] bytes = (byte[])value;
            this.Value = string.Format("{0}{1}{2}{3}", bytes[0], bytes[1], bytes[2], bytes[3]);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.SetValue(Value, ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.NonMetrologicalFirmwareVersion.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return values.NonMetrologicalFirmwareVersion.Value;
        }
    }
}