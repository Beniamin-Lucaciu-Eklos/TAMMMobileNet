using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Dlms.Types.Readings.Enrolling;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Readings.Enrolling;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Enrolling
{
    public class WhiteListCaptureObjectsForUniTSAttribute
        : EnrollingCaptureObjectsBaseAttribute<DLMSEnrollingDetectedListCaptureObjectsSearch<WhiteListCaptureObjectsForUniTSAttribute.DLMSWhiteListCaptureObjects>, WhiteListCaptureObjectsForUniTSAttribute.DLMSWhiteListCaptureObjects>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.WHITE_LIST };

        public WhiteListCaptureObjectsForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 21, 0, 2, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(WhiteListCaptureObjectsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public class DLMSWhiteListCaptureObjects : EnrollingCaptureObjects
        {
            protected override void OnAcquireRawValues()
            {
                this.PeerLdn = DLMSSystemTitle.ToLDN((byte[])RawValues[0]);
                uint seconds = (uint)RawValues[4];
                this.FirstDetectedUnixTime = seconds.UnixSecondsToUtcTime();
            }
        }
    }
}