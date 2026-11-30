using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace RETIAMM.Comm.Dlms.Attributes.UniTS.Communication
{
    public abstract class AutoConnectDestinationListForPushSetupBaseUniTS12Attribute : DLMSAttribute<DLMSDestinationParameters>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.SAC_IP;

        public AutoConnectDestinationListForPushSetupBaseUniTS12Attribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        {
            Value = new DLMSDestinationParameters();
        }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                TSM.DLMS.TypedValue TransportService = TSM.DLMS.TypedValue.CreateEnum(Value.TransportService);
                TSM.DLMS.TypedValue Destination = TSM.DLMS.TypedValue.CreateOctectString(ComposeDestination(Value.IpAddress, Value.Port));
                TSM.DLMS.TypedValue Message = TSM.DLMS.TypedValue.CreateEnum(Value.Message);
                return TSM.DLMS.TypedValue.CreateStruct(TransportService, Destination, Message);
            }
        }

        private static byte[] ComposeDestination(string ipAddress, string port)
        {
            string address = ipAddress + ":" + port;// $"{ipAddress}:{port}";
            byte[] destination = Encoding.ASCII.GetBytes(address);
            return destination;
        }

        protected override void OnAcquireValue(object value)
        {
            object[] destStructure = (object[])value;
            Value.TransportService = DLMSDestinationParameters.OriginalTransportService = (byte)destStructure[0];

            Value.Message = DLMSDestinationParameters.OriginalMessage = (byte)(destStructure[2]);

            byte[] destination = (byte[])destStructure[1];
            string[] addressItems = Encoding.ASCII.GetString(destination).Split(':');

            Value.IpAddress = addressItems[0];
            Value.Port = addressItems[1];
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

            DLMSDestinationParameters destinationParameters = new DLMSDestinationParameters();

            destinationParameters.TransportService = DLMSDestinationParameters.OriginalTransportService;
            destinationParameters.Message = DLMSDestinationParameters.OriginalMessage;
            destinationParameters.IpAddress = valuesForWriting.IPAddress.Value;
            destinationParameters.Port = valuesForWriting.Port.Value;

            SetValue(destinationParameters);

        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (Value != null)
            {
                valuesForReading.IPAddress.SetValue(Value.IpAddress, ValueException);
                valuesForReading.Port.SetValue(Value.Port, ValueException);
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

        public override DLMSDestinationParameters Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }

    }
}

