using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using RETIAMM.Comm.Enigma.Types;

namespace RETIAMM.Comm.Enigma.Attributes.EnigmaBase
{
    public class DeviceStatusMethod : EnigmaFieldBase<DeviceStatusChangeStructure>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.ENIGMA_NEXT,
            ModelParam.ENIGMA_DRONE_KOMPACT
        };

        public DeviceStatusMethod()
            : this(null)
        {
        }

        public DeviceStatusMethod(IDevice device)
            : base(0x21, DeviceFieldWriteMode.Exec, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new DeviceStatusChangeStructure();
            ActualStatus = DeviceStatus.InError;
            NewStatus = DeviceStatus.InError;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        //protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        //{
        //}

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForReading.Status.Value, valuesForWriting.Status.Value);
        }

        private void SetValue(DeviceStatus actualStatus, DeviceStatus newStatus)
        {
            if (actualStatus == DeviceStatus.InError)
                throw new ArgumentException("Actual Value not specified");

            if (newStatus == DeviceStatus.InError)
                throw new ArgumentException("New Value not specified");

            switch (newStatus)
            {
                case DeviceStatus.Normal:
                    Value.NewStatus = 1;
                    break;

                case DeviceStatus.Maintenance:
                    Value.NewStatus = 2;
                    break;

                case DeviceStatus.NotConfigured:
                    Value.NewStatus = 0;
                    break;

                default:
                    throw new InvalidOperationException(string.Format("Invalid operation: Actual value:{0} - New Value:{1}", actualStatus, newStatus));
            }

            ActualStatus = actualStatus;
            NewStatus = newStatus;

            SetValue(Value);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(NewStatus, ValueException);
        }

        private DeviceStatus ActualStatus { get; set; }

        private DeviceStatus NewStatus { get; set; }

        public override DeviceStatusChangeStructure Value { get; protected set; }
    }
}