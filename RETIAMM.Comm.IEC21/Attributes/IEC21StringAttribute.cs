using RETIAMM.Comm.IEC21.Helpers;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.IEC21.Attributes
{
    public abstract class IEC21StringAttribute : IEC21DeviceField<string>
    {
        public IEC21StringAttribute(int register, IDevice device, params ModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        public IEC21StringAttribute(int register, int registerCount, IDevice device, params ModelParam[] modelParams)
           : base(register, registerCount, device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            Value = value[0].RemoveNullTerminator();
        }

        public override string Value { get; protected set; }

        public override bool IsValid { get { return ValueException == null && Value != null; } }
    }

    public abstract class IEC2116BytesRegistriesAttribute : IEC21StringAttribute
    {
        public IEC2116BytesRegistriesAttribute(int register, int registerCount, IDevice device, params ModelParam[] modelParams)
            : base(register, registerCount, device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            string textValue = string.Empty;

            foreach (string sarValue in value)
            {
                textValue += sarValue.RemoveNullTerminator() ?? string.Empty;
            }

            Value = textValue.Trim();
        }

        public override IEC21TypedValue TypedValue
        {
            get
            {
                string[] registries = new string[RegistersCount];

                string safeValue = !Value.IsNullOrWhiteSpace() ? Value : string.Empty;

                for (int i = 0; i < RegistersCount; i++)
                {
                    registries[i] = string.Empty;

                    if (safeValue.Length >= i * 16)
                    {
                        registries[i] = safeValue.Length >= (i + 1) * 16
                                        ? safeValue.SubstringSafe(i * 16, (i + 1) * 16)
                                        : safeValue.SubstringSafe(i * 16);
                    }
                }

                IEC21TypedValue tv = new IEC21TypedValue();
                for (int i = 0; i < RegistersCount; i++)
                {
                    if (!registries[i].IsNullOrWhiteSpace())
                        tv.Add(Register + i, registries[i]);
                    else
                        break;
                }

                return tv;
            }
        }
    }
}