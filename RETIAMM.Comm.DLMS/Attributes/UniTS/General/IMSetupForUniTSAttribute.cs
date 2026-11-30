using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class IMSetupForUniTSAttribute : DLMSAttribute<DLMSIMSetupInfo>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.IM_SETUP;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.IM_SETUP };

        public IMSetupForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 94, 39, 30, 255 }, 1, 2, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DLMSIMSetupInfo();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IMSetupForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                return TSM.DLMS.TypedValue.CreateStruct(
                        TSM.DLMS.TypedValue.CreateSimple((byte)Value.Permission),
                        TSM.DLMS.TypedValue.CreateSimple((uint)Value.ScheduledTime),
                        TSM.DLMS.TypedValue.CreateSimple((ushort)Value.PresetDuration));
            }
        }

        protected override void OnAcquireValue(object value)
        {
            object[] imSetupStructure = (object[])value;
            this.Value.Permission = (DLMSIMSetupPermissionFlags)imSetupStructure[0];
            this.Value.ScheduledTime = (uint)imSetupStructure[1];
            this.Value.PresetDuration = (ushort)imSetupStructure[2];
        }

        public override DLMSIMSetupInfo Value { get; protected set; }
    }
}