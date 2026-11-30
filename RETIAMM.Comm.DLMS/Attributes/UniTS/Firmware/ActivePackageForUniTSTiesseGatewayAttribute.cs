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
    public class ActivePackageForUniTSTiesseGatewayAttribute : FirmwareVersionAttribute
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.FW_NM;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.FW_NM_TIESSE_GATEWAY };

        public ActivePackageForUniTSTiesseGatewayAttribute(IDevice device)
            : base(new byte[] { 0, 0, 0, 2, 0, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(ActivePackageForUniTSTiesseGatewayAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            this.Value = ((byte[])value).ToASCIIDecodedStringEmptyIfNull();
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