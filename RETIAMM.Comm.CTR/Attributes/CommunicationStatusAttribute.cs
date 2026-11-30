using System;
using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System.Collections.Generic;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.Comm.Ctr.Attributes
{
    public class CommunicationStatusAttribute : CtrFieldBase<CallResult>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.SAC_COMM_TEST };

        public CommunicationStatusAttribute(IDevice device)
            : base(CTRObj.StatoComunicazione, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CommunicationStatusAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            StrategyResult sr = base.OnAcquireRegisterValue(value as List<CTRPacket>);
            this.Value = sr.EsitoTestComunicazione;
        }

        public GsmStatus Status
        {
            get
            {
                GsmStatus status = GsmStatus.Undefined;

                if (this.Value != null)
                {
                    if (this.Value.InCorso == 1)
                        status = GsmStatus.CallInProgress;
                    else
                    {
                        status = FiotecHelpers.GetGsmStatus(this.Value.Esito);
                    }
                }

                return status;
            }
        }

        protected override void OnAcknowledgeReading(IDeviceValues valuesForReading)
        {
            try
            {
                GsmStatus status = Status;
                valuesForReading.GsmStatus.SetValue(status, this.ValueException);
            }
            catch (ValueExceptionBase ex)
            {
                InvalidateReading(ex, valuesForReading);
                throw ex;
            }
        }

        protected override void InvalidateReading(ValueExceptionBase exInvalidate, IDeviceValues valuesForReading)
        {
            valuesForReading.GsmStatus.Invalidate(exInvalidate);
        }

        protected override string BuildDescriptiveValue(IDeviceValues values)
        {
            string descriptiveValue = values.GsmStatus.ValueToString(false);
            return descriptiveValue;
        }

        public override CallResult Value { get; protected set; }
    }
}