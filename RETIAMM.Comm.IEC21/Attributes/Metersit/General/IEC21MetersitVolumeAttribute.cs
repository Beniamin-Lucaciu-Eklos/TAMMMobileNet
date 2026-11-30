using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts;
using RETIAMM.Comm.IEC21.Helpers;
using System.Globalization;

namespace RETIAMM.Comm.IEC21.Attributes.Metersit.General
{
    public abstract class IEC21MetersitVolumeAttribute : IEC21DeviceField<double>
    {
        protected UnitMeasures _unitMeasure;

        public IEC21MetersitVolumeAttribute(int register, IDevice device, params ModelParam[] modelParams)
            : base(register, device, modelParams)
        {
        }

        protected override void OnAcquireValue(string[] value)
        {
            string textValue = value[0];
            int conversionfactor;

            if (textValue.Contains(IEC21Helper.IECFieldsSeparator))
            {
                const int MLtoMCConversionFactor = 6;
                const int LtoMCConversionFactor = 3;
                const string umML = "ml";
                const string umL = "l";

                string[] textValues = textValue.Split(IEC21Helper.IECFieldsSeparator);
                textValue = textValues[0].With(x => x.Replace(",", "."));
                string unitMeasure = textValues[1].With(x => x.ToLower());

                switch (unitMeasure)
                {
                    case umML:
                        _unitMeasure = UnitMeasures.ML;
                        conversionfactor = MLtoMCConversionFactor;
                        break;

                    case umL:
                        _unitMeasure = UnitMeasures.L;
                        conversionfactor = LtoMCConversionFactor;
                        break;

                    default:
                        _unitMeasure = UnitMeasures.Mc;
                        conversionfactor = 0;
                        break;
                }
            }
            else
            {
                _unitMeasure = UnitMeasures.Mc;
                conversionfactor = 0;
            }

            double parsedValue = textValue.TryParseAsDouble(CultureInfo.InvariantCulture) ?? 0;
            Value = parsedValue * Math.Pow(10, -(conversionfactor));
        }

        public override double Value { get; protected set; }
    }
}