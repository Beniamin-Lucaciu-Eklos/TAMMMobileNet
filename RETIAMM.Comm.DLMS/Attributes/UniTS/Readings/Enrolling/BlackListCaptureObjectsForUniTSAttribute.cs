using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices.Readings.Enrolling;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Comm.Dlms.Types.Readings.Enrolling;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Dlms.Attributes.DlmsBase.Readings.Enrolling;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Readings.Enrolling
{
    public class BlackListCaptureObjectsForUniTSAttribute
        : EnrollingCaptureObjectsBaseAttribute<DLMSEnrollingDetectedListCaptureObjectsSearch<BlackListCaptureObjectsForUniTSAttribute.DLMSBlackListCaptureObjects>, BlackListCaptureObjectsForUniTSAttribute.DLMSBlackListCaptureObjects>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.BLACK_LIST };

        public BlackListCaptureObjectsForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 21, 0, 3, 255 }, 7, 2, device, SupportedMicroOpeParam , SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(BlackListCaptureObjectsForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public class DLMSBlackListCaptureObjects : EnrollingCaptureObjects
        {
            protected override void OnAcquireRawValues()
            {
                uint seconds = (uint)RawValues[0];
                this.FirstDetectedUnixTime = seconds.UnixSecondsToUtcTime();

                this.PeerLdn = DLMSSystemTitle.ToLDN((byte[])RawValues[1]);
            }
        }
    }
}