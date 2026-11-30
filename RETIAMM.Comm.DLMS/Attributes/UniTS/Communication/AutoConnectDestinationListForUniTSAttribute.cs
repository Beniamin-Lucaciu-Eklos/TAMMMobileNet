using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public class AutoConnectDestinationListForUniTSAttribute : DLMSAttribute<List<string>>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.SAC_IP;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_IP };

        private const int MaxAllowedDestinationsCount = 1;

        public AutoConnectDestinationListForUniTSAttribute(IDevice device)
            : base(new byte[] { 0, 0, 2, 1, 0, 255 }, 29, 6, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(AutoConnectDestinationListForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public bool UseOctets { get; set; }

        public override TSM.DLMS.TypedValue TypedValue { get { return GetTypedValue(); } }

        protected TSM.DLMS.TypedValue GetTypedValue()
        {
            TSM.DLMS.TypedValue[] typedDestinations = null;

            if (Value != null && Value.Count > 0)
            {
                typedDestinations = new TSM.DLMS.TypedValue[MaxAllowedDestinationsCount];

                for (int i = 0; i < MaxAllowedDestinationsCount; i++)
                {
                    typedDestinations[i] = GetTypedDestination(Value[i]);
                }
            }

            TSM.DLMS.TypedValue typedArray = typedDestinations != null ? TSM.DLMS.TypedValue.CreateArray(typedDestinations) : TSM.DLMS.TypedValue.CreateArray();
            return typedArray;
        }

        protected virtual TSM.DLMS.TypedValue GetTypedDestination(string destination)
        {
            if (UseOctets)
            {
                return destination.ToOctetString();
            }
            else
            {
                return destination.ToVisibleString();
            }
        }

        protected override void OnAcquireValue(object value)
        {
            List<string> destinations = new List<string>();

            foreach (object item in (object[])value)
            {
                string destination = item is string ? (string)item : ((byte[]) item).ToASCIIDecodedStringNullIfEmpty();

                if (!destination.IsNullOrEmpty())
                    destinations.Add(destination.RemoveNullTerminator());
            }

            Value = destinations;
        }

        public void SetValue(string hostAddress, string port)
        {
            List<string> destinations = new List<string>();

            if (!port.IsNullOrWhiteSpace())
                destinations.Add(string.Format("{0}:{1}", hostAddress, port));
            else
                destinations.Add(hostAddress);

            base.SetValue(destinations);
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.Port.Value);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (Value != null && Value.Count > 0)
            {
                string[] destinationParts = Value[0].Split(':');
                valuesForReading.IPAddress.SetValue(destinationParts.Length > 0 ? destinationParts[0] : null);
                valuesForReading.Port.SetValue(destinationParts.Length > 1 ? destinationParts[1] : null);
            }
            else
            {
                valuesForReading.IPAddress.SetValue(null, null);
                valuesForReading.Port.SetValue(null, null);
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.IPAddress.SetValue(valuesForWriting.IPAddress.Value, valuesForWriting.IPAddress.ValueException);
            valuesForReading.Port.SetValue(valuesForWriting.Port.Value, valuesForWriting.Port.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.IPAddress.Invalidate(exInvalidate);
            valuesForReading.Port.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return Value != null ? Value.FirstOrDefault() : null;
        }

        public override List<string> Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null && Value.Count > 0 && Value.Count <= MaxAllowedDestinationsCount; } }
    }
}
