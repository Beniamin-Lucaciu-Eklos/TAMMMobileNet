using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Types.Readings.Enrolling;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Readings.Enrolling;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Enrolling
{
    public class EnrolledDetectedListCaptureObjectsForUniTSAttribute
        : EnrollingCaptureObjectsBaseAttribute<DLMSEnrollingDetectedListCaptureObjectsSearch<EnrolledDetectedListCaptureObjectsForUniTSAttribute.DLMSEnrolledDetectedListCaptureObjects>, EnrolledDetectedListCaptureObjectsForUniTSAttribute.DLMSEnrolledDetectedListCaptureObjects>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.ENROLLED_DETECTED_LIST };

        public EnrolledDetectedListCaptureObjectsForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 1, 21, 0, 1, 255 }, 7, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(EnrolledDetectedListCaptureObjectsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public class DLMSEnrolledDetectedListCaptureObjects : EnrollingCaptureObjects
        {
            protected override void OnAcquireRawValues()
            {
                uint seconds;

                seconds = (uint)RawValues[0];
                this.LastDetectedUnixTime = seconds.UnixSecondsToUtcTime();

                seconds = (uint)RawValues[1];
                this.FirstDetectedUnixTime = seconds.UnixSecondsToUtcTime();

                this.PeerLdn = DLMSSystemTitle.ToLDN((byte[])RawValues[2]);
            }
        }
    }
}