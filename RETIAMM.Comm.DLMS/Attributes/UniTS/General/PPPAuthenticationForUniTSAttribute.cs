using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TSM;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Dlms.Types.General;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using ClientResources = RETIAMM.Resources.ResourcesHelper;

namespace RETIAMM.Comm.Dlms.Attributes.UniTS.General
{
    public class PPPAuthenticationForUniTSAttribute : DLMSAttribute<DLMSPAPLogin>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.APN_USN;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.APN_USN };

        public PPPAuthenticationForUniTSAttribute(IDevice device)
            : this(new byte[] { 0, 0, 25, 3, 0, 255 }, 44, 5, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PPPAuthenticationForUniTSAttribute(byte[] obis, int classID, int id, IDevice device)
           : this(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public PPPAuthenticationForUniTSAttribute(byte[] obis, int classID, int id, IDevice device, MicroOperationParam microOpeParam, params ModelParam[] modelParams)
            : base(obis, classID, id, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(PPPAuthenticationForUniTSAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }


        public override TSM.DLMS.TypedValue TypedValue
        {
            get
            {
                if (!Value.Username.IsNullOrEmpty())
                {
                    return TSM.DLMS.TypedValue.CreateStruct(
                                                        Value.Username.ToOctetString(),
                                                        Value.Password.ToOctetString()
                                                        );
                }
                else
                {
                    string nullString = null;
                    return TSM.DLMS.TypedValue.CreateStruct(
                                                         nullString.ToOctetString(),
                                                         nullString.ToOctetString()
                                                         );
                }
            }
        }

        protected override void OnAcquireValue(object value)
        {
            DLMSPAPLogin pap = new DLMSPAPLogin();

            if ((value as object[]) != null)
            {
                object[] PAPStructure = (object[])value;
                pap.Username = (PAPStructure[0] as byte[]).ToASCIIDecodedStringEmptyIfNull();
                pap.Password = (PAPStructure[1] as byte[]).ToASCIIDecodedStringEmptyIfNull();
            }

            Value = pap;
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DLMSPAPLogin login = new DLMSPAPLogin(valuesForWriting.Username.Value, valuesForWriting.Password.Value);
            SetValue(login);
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            if (IsValid && Value != null)
            {
                valuesForReading.Username.SetValue(Value.Username);
                valuesForReading.Password.SetValue(Value.Password);
            }
            else
            {
                valuesForReading.Username.SetValue(null, null);
                valuesForReading.Password.SetValue(null, null);
            }
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Username.SetValue(valuesForWriting.Username.Value, valuesForWriting.Username.ValueException);
            valuesForReading.Password.SetValue(valuesForWriting.Password.Value, valuesForWriting.Password.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Username.Invalidate(exInvalidate);
            valuesForReading.Password.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            return string.Format("{0}:{1}, {2}:{3}", ClientResources.GetResourceString("Username"), values.Username.Value,
                                                        ClientResources.GetResourceString("Password"), values.Password.Value);
        }

        public override DLMSPAPLogin Value { get; protected set; }

        public override bool IsValid
        {
            get
            {
                return ValueException == null && Value != null && !Value.Username.IsNullOrWhiteSpace() && !Value.Password.IsNullOrWhiteSpace();
            }
        }
    }
}