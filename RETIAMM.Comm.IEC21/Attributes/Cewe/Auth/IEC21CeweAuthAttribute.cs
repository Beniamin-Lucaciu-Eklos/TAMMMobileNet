using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.IEC21.Attributes.Cewe.General;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.IEC21.Attributes.Cewe.Auth
{
	internal class IEC21CeweAuthAttribute : IEC21StringAttribute
	{
		protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] {ModelParam.KEYS_FOR_AUTHENTICATION};

		public IEC21CeweAuthAttribute(IDevice device)
			: base(0x0, device, SupportedModelParams)
		{
		}

		public static DeviceFieldInfo CreateInfo()
		{
			return new DeviceFieldInfo(typeof (IEC21CeweAuthAttribute), SupportedModelParams);
		}

		protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
		{
			valuesForReading.SerialNumber.SetValue(Value, ValueException);
		}

		protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
		{
			valuesForReading.SerialNumber.Invalidate(exInvalidate);
		}
	}
}
