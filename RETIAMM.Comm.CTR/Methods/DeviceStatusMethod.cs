using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class DeviceStatusMethod : CtrFieldBase<ushort?>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned; // TODO
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.CHANGE_UNITS_STATUS }; 

        public DeviceStatus ActualStatus { get; private set; }
        public DeviceStatus NewStatus { get; private set; }

        public DeviceStatusMethod(IDevice device)
            : base(CTRObj.SetConfigurationStatus, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            this.Value = 0;
            ActualStatus = DeviceStatus.InError;
            NewStatus = DeviceStatus.InError;
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(DeviceStatusMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.Status.SetValue(valuesForWriting.Status.Value, valuesForWriting.Status.ValueException);
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.Status.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.Status.ValueToString(false);
            return descriptiveValue;
        }

        public override ushort? Value { get; protected set; }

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

            ushort scriptID = 0;

            if (newStatus == DeviceStatus.Normal)
            {
                if (actualStatus == DeviceStatus.NotConfigured)
                    scriptID = 1;
                else if (actualStatus == DeviceStatus.Maintenance)
                    scriptID = 3;
                else
                    throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));

            }
            else if (newStatus == DeviceStatus.Maintenance)
            {
                if(Device.Model.Name == DeviceModelNames.FAST_GENIUS) //Lo stato manutenzione non è supportato dal FAST GENIUS, lo blocca!
                    throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));


                if (actualStatus == DeviceStatus.Normal)
                    scriptID = 2;
                else
                    throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));
            }
            else if (newStatus == DeviceStatus.NotConfigured)
            {
                throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));
            }
            else
            {
                throw new ArgumentException(String.Format("Invalid operation: Actual Value: {0} - New Value: {1}", actualStatus, newStatus));
            }

            this.ActualStatus = actualStatus;
            this.NewStatus = newStatus;
            SetValue(scriptID);
        }

        public override List<CTRPacket> RetrieveExecPacket()
        {
            return PacketBuilder.BuildExecPackets(Device.Model, Value.ToString(), ObjID);
        }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }
    }
}