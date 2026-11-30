using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings
{
    public class MiniDLAnalysisDataViewModel : RETIAMMViewModelBase
    {
        private DeviceValueInfo<MiniDLAnalysisData> _originalValue;

        public MiniDLAnalysisDataViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            _originalValue = new DeviceValueInfo<MiniDLAnalysisData>(this, "DeviceMiniDLAnalysisData");
            _originalValue.Value = new MiniDLAnalysisData();

            TS = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("TS"));
            PS = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("PS"));
            THS = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("THS"));
            TGR = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("TGR"));
            PGR = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("PGR"));
            N2 = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("N2"));
            CO2 = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("CO2"));
            H2 = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("H2"));
            CO = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("CO"));
            RHOS = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("RHOS"));
            HV = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("HV"));
            TD = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("TD"));
            PD = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("PD"));
            TH = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("TH"));
            GRGR = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("GRGR"));

            ZFormulas = ObservableCollectionsHelper.UIMiniDLMiniDLCompressibilityFormulas();
            SelectedZFormula = new RETIAMMValueInfo<KVPair<MiniDLCompressibilityFormula, string>>(this, "SelectedZFormula");

            ZSP = new RETIAMMValueInfo<string>(this, FormatValidationPropertyWithParentPropertyName("ZSP"));
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            this.AddValidationForAnalysisDataFloatProperty(context, TS, _originalValue.Value.TS);

            this.AddValidationForAnalysisDataFloatProperty(context, PS, _originalValue.Value.PS);

            this.AddValidationForAnalysisDataFloatProperty(context, THS, _originalValue.Value.THS);

            this.AddValidationForAnalysisDataFloatProperty(context, TGR, _originalValue.Value.TGR);

            this.AddValidationForAnalysisDataFloatProperty(context, PGR, _originalValue.Value.PGR);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, N2, _originalValue.Value.N2, 0f, 15f);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, CO2, _originalValue.Value.CO2, 0f, 30f);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, H2, _originalValue.Value.H2, 0f, 10f);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, CO, _originalValue.Value.CO, 0f, 3f);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, RHOS, _originalValue.Value.RHOS, 0.6f, 0.9999f);

            this.AddValidationForAnalysisDataFloatProperty(context, HV, _originalValue.Value.HV);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, TD, _originalValue.Value.TD, 273.15f, 333.15f);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, PD, _originalValue.Value.PD, 0.8f, 1.016f);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, TH, _originalValue.Value.TH, 273.15f, 333.15f);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, GRGR, _originalValue.Value.GRGR, 0.55f, 1.0f);

            this.AddValidationForSelectedZFormula(context, SelectedZFormula, _originalValue.Value.ZFormula);

            this.AddValidationForAnalysisDataWithRangeFloatProperty(context, ZSP, _originalValue.Value.ZSP, 0.0f, 2.0f);
        }

        public void Bind(IMiniDLAnalysisData originalValue)
        {
            base.Bind();

            _originalValue.Value.GetValuesFrom(originalValue);

            string floatFormat = "G10";
            string floatValue;

            floatValue = _originalValue.Value.TS.IsValid ? _originalValue.Value.TS.Value.ToString(floatFormat) : null;
            TS.SetValue(floatValue);

            floatValue = _originalValue.Value.PS.IsValid ? _originalValue.Value.PS.Value.ToString(floatFormat) : null;
            PS.SetValue(floatValue);

            floatValue = _originalValue.Value.THS.IsValid ? _originalValue.Value.THS.Value.ToString(floatFormat) : null;
            THS.SetValue(floatValue);

            floatValue = _originalValue.Value.TGR.IsValid ? _originalValue.Value.TGR.Value.ToString(floatFormat) : null;
            TGR.SetValue(floatValue);

            floatValue = _originalValue.Value.PGR.IsValid ? _originalValue.Value.PGR.Value.ToString(floatFormat) : null;
            PGR.SetValue(floatValue);

            floatValue = _originalValue.Value.N2.IsValid ? _originalValue.Value.N2.Value.ToString(floatFormat) : null;
            N2.SetValue(floatValue);

            floatValue = _originalValue.Value.CO2.IsValid ? _originalValue.Value.CO2.Value.ToString(floatFormat) : null;
            CO2.SetValue(floatValue);

            floatValue = _originalValue.Value.H2.IsValid ? _originalValue.Value.H2.Value.ToString(floatFormat) : null;
            H2.SetValue(floatValue);

            floatValue = _originalValue.Value.CO.IsValid ? _originalValue.Value.CO.Value.ToString(floatFormat) : null;
            CO.SetValue(floatValue);

            floatValue = _originalValue.Value.RHOS.IsValid ? _originalValue.Value.RHOS.Value.ToString(floatFormat) : null;
            RHOS.SetValue(floatValue);

            floatValue = _originalValue.Value.HV.IsValid ? _originalValue.Value.HV.Value.ToString(floatFormat) : null;
            HV.SetValue(floatValue);

            floatValue = _originalValue.Value.TD.IsValid ? _originalValue.Value.TD.Value.ToString(floatFormat) : null;
            TD.SetValue(floatValue);

            floatValue = _originalValue.Value.PD.IsValid ? _originalValue.Value.PD.Value.ToString(floatFormat) : null;
            PD.SetValue(floatValue);

            floatValue = _originalValue.Value.TH.IsValid ? _originalValue.Value.TH.Value.ToString(floatFormat) : null;
            TH.SetValue(floatValue);

            floatValue = _originalValue.Value.GRGR.IsValid ? _originalValue.Value.GRGR.Value.ToString(floatFormat) : null;
            GRGR.SetValue(floatValue);

            KVPair<MiniDLCompressibilityFormula, string> compressibilityFormula = _originalValue.Value.ZFormula.IsValid
                                                ? ZFormulas.FirstOrDefault(x => x.Key == _originalValue.Value.ZFormula.Value)
                                                : null;
            SelectedZFormula.SetValue(compressibilityFormula);

            ZSP.SetValue(_originalValue.Value.ZSP.IsValid ? _originalValue.Value.ZSP.Value.ToString() : null);

            Validate();
        }

        public void OnSetupActivityForWriting(IDeviceValues valuesForWriting)
        {
            valuesForWriting.MiniDL.AnalysisData.TS.SetValue(TS.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.PS.SetValue(PS.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.THS.SetValue(THS.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.TGR.SetValue(TGR.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.PGR.SetValue(PGR.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.N2.SetValue(N2.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.CO2.SetValue(CO2.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.H2.SetValue(H2.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.CO.SetValue(CO.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.RHOS.SetValue(RHOS.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.HV.SetValue(HV.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.TD.SetValue(TD.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.PD.SetValue(PD.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.TH.SetValue(TH.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.GRGR.SetValue(GRGR.Value.TryParseAsFloat() ?? 0);
            valuesForWriting.MiniDL.AnalysisData.ZFormula.SetValue(SelectedZFormula.Value.Key);
            valuesForWriting.MiniDL.AnalysisData.ZSP.SetValue(ZSP.Value.TryParseAsFloat() ?? 0);
        }

        public RETIAMMValueInfo<string> TS { get; protected set; }

        public RETIAMMValueInfo<string> PS { get; protected set; }

        public RETIAMMValueInfo<string> THS { get; protected set; }

        public RETIAMMValueInfo<string> TGR { get; protected set; }

        public RETIAMMValueInfo<string> PGR { get; protected set; }

        public RETIAMMValueInfo<string> N2 { get; protected set; }

        public RETIAMMValueInfo<string> CO2 { get; protected set; }

        public RETIAMMValueInfo<string> H2 { get; protected set; }

        public RETIAMMValueInfo<string> CO { get; protected set; }

        public RETIAMMValueInfo<string> RHOS { get; protected set; }

        public RETIAMMValueInfo<string> HV { get; protected set; }

        public RETIAMMValueInfo<string> TD { get; protected set; }

        public RETIAMMValueInfo<string> PD { get; protected set; }

        public RETIAMMValueInfo<string> TH { get; protected set; }

        public RETIAMMValueInfo<string> GRGR { get; protected set; }

        public ObservableCollectionEx<KVPair<MiniDLCompressibilityFormula, string>> ZFormulas { get; protected set; }

        public RETIAMMValueInfo<KVPair<MiniDLCompressibilityFormula, string>> SelectedZFormula { get; protected set; }

        public RETIAMMValueInfo<string> ZSP { get; protected set; }
    }
}