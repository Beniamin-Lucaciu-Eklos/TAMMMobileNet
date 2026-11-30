using RETIAMM.Comm.IEC21.Helpers;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public abstract class IEC21MetersitDeviceStatusBaseAttribute : IEC21DeviceField<DeviceStatus>
    {
        private const string Normal = "1";
        private const string NotConfigured = "0";

        public IEC21MetersitDeviceStatusBaseAttribute(IDevice device, params ModelParam[] modelParams)
            : base(3002, device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            SetValue(value[0] == Normal ? DeviceStatus.Normal : DeviceStatus.NotConfigured);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.Status.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            valuesForReading.Status.SetValue(Value, ValueException);
            //Lo stato determina anche la comunicazione con il sac e con il concentratore
            bool isNormalDeviceStatus = Value == DeviceStatus.Normal;
            UniTSPM1NetworkStatusModeFlags rfMode = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.RFMode, isNormalDeviceStatus);
            valuesForReading.PM1NetworkStatus.SetValue(rfMode);
            valuesForReading.SACCommunicationEnabled.SetValue(isNormalDeviceStatus);
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);

            bool isNormalDeviceStatus = valuesForWriting.Status.Value == DeviceStatus.Normal;
            UniTSPM1NetworkStatusModeFlags rfMode = new UniTSPM1NetworkStatusModeFlags(DLMSPM1NetworkStatusMode.RFMode, isNormalDeviceStatus);
            valuesForReading.PM1NetworkStatus.SetValue(rfMode, valuesForWriting.Status.ValueException);
            valuesForReading.SACCommunicationEnabled.SetValue(isNormalDeviceStatus, valuesForWriting.Status.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
            valuesForReading.PM1NetworkStatus.Invalidate(exInvalidate);
            valuesForReading.SACCommunicationEnabled.Invalidate(exInvalidate);
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();
                tv.Add(Register, Value == DeviceStatus.Normal ? Normal : NotConfigured);
                return tv;
            }
        }
        public override DeviceStatus Value { get; protected set; }

        public override bool IsValid { get { return this.ValueException == null && this.Value != DeviceStatus.InError; } }
    }

    public class IEC21MetersitDeviceStatusAttribute : IEC21MetersitDeviceStatusBaseAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.UNITS_STATUS };

        public IEC21MetersitDeviceStatusAttribute(IDevice device)
            : base(device, SupportedModelParams)
        {
        }
        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitDeviceStatusAttribute), SupportedModelParams);
        }
    }
}
