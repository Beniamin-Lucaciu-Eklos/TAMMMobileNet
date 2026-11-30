using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Comm.IEC21.Helpers;
using System.Globalization;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.Communication
{
    public class IEC21MetersitPassiveGSMProfileActivationAttribute : IEC21StringAttribute
    {
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.GSM_PROFILE_METERSIT };

        public IEC21MetersitPassiveGSMProfileActivationAttribute(IDevice device)
            : base(4260, device, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(IEC21MetersitPassiveGSMProfileActivationAttribute), SupportedModelParams);
        }

        protected override void OnAcquireValue(string[] value)
        {
            int secondsFrom2010ToNextActivation = value[0].TryParseAsInt() ?? 0;

            var dtValue = Constants.MetersitDomusNextGenesisDateTime.Date + TimeSpan.FromSeconds(secondsFrom2010ToNextActivation);

            Value = dtValue.PackDateTimeyyyyMMddHHmmss();
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                IEC21TypedValue tv = new IEC21TypedValue();

                DateTime dtValue = Value.UnPackDateTimeyyyyMMddHHmmss() ?? DateTime.Now;
                string secondsFromGenesisToNextActivation = (dtValue - Constants.MetersitDomusNextGenesisDateTime).TotalSeconds.ToString(CultureInfo.InvariantCulture);

                tv.Add(Register, secondsFromGenesisToNextActivation);

                return tv;
            }
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DateTime dtInThePast = Constants.MetersitDomusNextGenesisDateTime.Date.AddHours(1);
            SetValue(dtInThePast.PackDateTimeyyyyMMddHHmmss());
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
        }
    }
}