using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using TSM;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Events
{
    public class PM1LogBookCaptureObjectsForUniTSAttribute : DLMSAttribute<List<PM1LogBookCaptureObjects>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.PM1_LOGBOOK;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.PM1_LOGBOOK };

        public PM1LogBookCaptureObjectsForUniTSAttribute(IDevice device)
            : base(new byte[] { 7, 0, 99, 98, 6, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new List<PM1LogBookCaptureObjects>();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PM1LogBookCaptureObjectsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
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

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            //EX999            return value != null ? string.Format(ClientResources.GetResourceString("PM1LogBookResultMask"), DLMSSystemTitle.ToLDN(value.PeerMacAddress), value.ReceivedRSSI.PowerdBm, value.PhyTransmittingERPower.PowerdBm) : string.Empty;
            return null;
        }

        public override List<PM1LogBookCaptureObjects> Value { get; protected set; }
    }
}