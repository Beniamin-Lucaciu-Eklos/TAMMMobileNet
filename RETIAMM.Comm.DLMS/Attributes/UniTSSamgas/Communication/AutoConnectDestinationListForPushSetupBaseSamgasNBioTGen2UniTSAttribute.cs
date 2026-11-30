using RETIAMM.Comm.Dlms.Attributes.UniTS.Communication;
using RETIAMM.Comm.Dlms.Helpers;
using RETIAMM.Comm.Dlms.Types;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace RETIAMM.Comm.Dlms.Attributes.UniTSNBIoT.Communication
{
    public abstract class AutoConnectDestinationListForPushSetupBaseSamgasNBioTGen2UniTSAttribute : AutoConnectDestinationListForPushSetupBaseUniTS12Attribute
    {
        public AutoConnectDestinationListForPushSetupBaseSamgasNBioTGen2UniTSAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, microOpeParam, modelParams)
        { }

        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                TSM.DLMS.TypedValue TransportService = TSM.DLMS.TypedValue.CreateEnum(Value.TransportService);
                TSM.DLMS.TypedValue Destination = TSM.DLMS.TypedValue.CreateOctectString(DLMSHelper.ComposeNBioTDestinationForSamgasGen2(Value.IpAddress, Value.Port));
                TSM.DLMS.TypedValue Message = TSM.DLMS.TypedValue.CreateEnum(Value.Message);
                return TSM.DLMS.TypedValue.CreateStruct(TransportService, Destination, Message);
            }
        }

        protected override void OnAcquireValue(object value)
        {
            object[] destStructure = (object[])value;
            Value.TransportService = DLMSDestinationParameters.OriginalTransportService = (byte)destStructure[0];

            byte[] Destination = (byte[])destStructure[1];
            Value.Message = DLMSDestinationParameters.OriginalMessage = (byte)(destStructure[2]);
            Value.IpAddress = string.Format("{0}.{1}.{2}.{3}", Destination[3], Destination[4], Destination[5], Destination[6]);
            Value.Port = (((UInt16)Destination[7] * 256) + (UInt16)Destination[8]).ToString();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {

            DLMSDestinationParameters destinationParameters = new DLMSDestinationParameters();

            destinationParameters.TransportService = 1;
            destinationParameters.Message = 0;
            destinationParameters.IpAddress = valuesForWriting.IPAddress.Value;
            destinationParameters.Port = valuesForWriting.Port.Value;

            SetValue(destinationParameters);

        }
    }
}

