using RETIAMM.Common;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DBEnum;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.Tools.DeviceModels
{
    public sealed class KnownDeviceModels : IKnownDeviceModels
    {
        public const string FiorentiniDefaultKeyT = "4d5944554d4d59474c4f42414c4b4559";
        public const string DigicomDefaultKeyT = "008E08C8B3D109C6B0FBA71E04504036";
        public const string TiesseDefaultKeyT = "4d5944554d4d59474c4f42414c4b4559";
        public const string LandisGyrDefaultKeyT =
#if !DEBUG
            "4d5944554d4d59474c4f42414c4b4559";
#else
            "22000000000000000000000000000000";
#endif

        public const string HPMeterDefaultKeyT = "00000000000000000000000000000002";
        public const string HPMeterDefaultKeyC = "4d5944554d4d59474c4f42414c4b4559";

        public const string MenowattDefaultKeyT = "85E28AFCCF0F03282DA4C78984F7E4C3";
        public const string TerranovaDefaultKeyT = "4d5944554d4d59474c4f42414c4b4559";
        public const string TerranovaDefaultKeyC = "4d5944554d4d59474c4f42414c4b4559";

        //public const string ItronGallusITGG034200160271DefaultLLSPassword = "6e62586673613075";
        public const string ItronGallusITGG034200160272DefaultLLSPassword = "4e5a316e35764b67";
        public const string ItronGallusITGG034200160271DefaultLLSPassword = "365277726C69576D";
        public const string ItronRF1ITGSTI13000005969Password = "E0B947E4407ED7DCAF19C9D47AF853F8C9E6CA5A77C8A8D2649786C0";
        public const string ItronRF1ITGF030203031551Password = "4d4f634849553369";
        public const string ItronRF1ITGF030203031556Password = "674269624b697055";

        public const string ManufacturerFiorentini = "FIO";
        public const string ManufacturerSamgas = "SMG";
        public const string ManufacturerLandis = "LGB";
        public const string ManufacturerDigicom = "DGC";
        public const string ManufacturerTiesse = "GWT";
        public const string ManufacturerAEM = "AEM";
        public const string ManufacturerMeterItalia = "MIT";
        public const string ManufacturerCPLConcordia = "CPL";
        public const string ManufacturerMenowatt = "MNW";
        public const string ManufacturerItron = "ITG";
        public const string ManufacturerMetersit = "MTS";
        public const string ManufacturerCewe = "CW";
        public const string ManufacturerTerranova = "TNV";
        public const string ManufacturerHPMeter = "HPM";
        public const string ManufacturerJanz = "JCE";

        private static readonly Lazy<KnownDeviceModels> _instance = new Lazy<KnownDeviceModels>(() => new KnownDeviceModels());

        public static KnownDeviceModels Instance { get { return _instance.Value; } }

        private KnownDeviceModels()
        {
            _knownModels = BuildKnownDeviceModelList();
        }

        private List<IDeviceModel> _knownModels;
        private List<IDeviceModel> BuildKnownDeviceModelList()
        {
            return (new List<IDeviceModel>())
                    .AddF(new UndefinedDeviceModel())
                    .AddF(new DigicomGatewayDeviceModel())
                    .AddF(new FiorentiniExplorerMiniDeviceModel())
                    .AddF(new FiorentiniExplorerMiniDLDeviceModel())
                    .AddF(new FiorentiniExplorerMiniEVCDDeviceModel())
                    .AddF(new FiorentiniExplorerPlusDeviceModel())
                    .AddF(new FiorentiniExplorerZeroDeviceModel())
                    .AddF(new FiorentiniHMDeviceModel())
                    .AddF(new HpMeterGsmDeviceModel())
                    .AddF(new ItronGallusCellDeviceModel())
                    .AddF(new ItronRF1sVGDeviceModel())
                    .AddF(new LandisGyr169DeviceModel())
                    .AddF(new MenowattGatewayDeviceModel())
                    .AddF(new MetersitDomusNextGSMDeviceModel())
                    .AddF(new SamgasRseGsmBaseDeviceModel())
                    .AddF(new SamgasRseGsmFwDigicomDeviceModel())
                    .AddF(new SamgasRseGsmFw301DeviceModel())
                    .AddF(new SamgasRseGsmFw302DeviceModel())
                    .AddF(new SamgasRseGsmFw500AndLatestDeviceModel())
                    .AddF(new SamgasRse169BaseDeviceModel())
                    .AddF(new SamgasRse169FwDigicomDeviceModel())
                    .AddF(new SamgasRse169Fw400DeviceModel())
                    .AddF(new SamgasRse169Fw401DeviceModel())
                    .AddF(new SamgasRse169Fw402DeviceModel())
                    .AddF(new SamgasRse169Fw601OrLatestDeviceModel())
                    .AddF(new SamgasRseNBIoTDeviceModel())
                    .AddF(new TecnosystemCuboDeviceModel())
                    .AddF(new TecnosystemPitagoraDeviceModel())
                    .AddF(new Terranova169DeviceModel())
                    .AddF(new TerranovaGatewayDeviceModel())
                    .AddF(new TiesseGatewayDeviceModel())
                    .AddF(new TecnosystemDroneKompactDeviceModel())
                    .AddF(new AEMEUS2169DeviceModel())
                    .AddF(new AEMEUS169DeviceModel())
                    .AddF(new AEMEUSGSMDeviceModel())
                    .AddF(new CewePrometerV1DeviceModel())
                    .AddF(new CewePrometerV2DeviceModel())
                    .AddF(new ItronGallussVGR1DeviceModel())
                    .AddF(new ItronGallussVGR2DeviceModel())
                    .AddF(new MeterItaliaEG4EF4169DeviceModel())
                    .AddF(new MeterItaliaEG4EF4GsmDeviceModel())
                    .AddF(new CPLConcordiaEcor3DeviceModel())
                    .AddF(new MetrixMX3000DeviceModel())
                    .AddF(new SacofgasPhDeviceModel())
#if DEBUG
                    .AddF(new TecnosystemNextDeviceModel())
                    .AddF(new MeterItaliaEcor4DeviceModel())
                    .AddF(new MeterItaliaEcor3DeviceModel())
                    .AddF(new MetersitDomusNext169DeviceModel())
                    .AddF(new FastGeniusDeviceModel())
                    .AddF(new CPLConcordiaEGXDeviceModel())
                    .AddF(new ElgasPicoElcorG16DeviceModel())
                    .AddF(new CPLConcordiaF4DeviceModel())
                    .AddF(new CewePrometerV1DeviceModel())
                    .AddF(new JanzC3801R4LRFNBIoTDeviceModel())
                    .AddF(new JanzB2801R2R4LRFNBIoTDeviceModel())
#endif
;
        }

        public IDeviceModel GetUndefinedDeviceModel()
        {
            return GetKnownDeviceModel(DeviceModelNames.UNDEFINED);
        }

        public IDeviceModel GetKnownDeviceModel(string modelNameDBValue)
        {
            DeviceModelNames modelName;
            if (DBEnum<DeviceModelNames>.TryParseDBValue(modelNameDBValue, out modelName))
                return GetKnownDeviceModel(modelName);
            else
                return GetUndefinedDeviceModel();
        }

        public IDeviceModel GetKnownDeviceModel(DeviceModelNames modelName)
        {
            IDeviceModel knownModel = _knownModels.FirstOrDefault(x => x.Name == modelName);
            return Clone(knownModel);
        }

        private DeviceModel Clone(IDeviceModel model)
        {
            DeviceModel clonedModel;
            if (model != null)
            {
                clonedModel = new DeviceModel(model.ManufacturerDescription, model.Name, model.Protocol, model.ProtocolVersion, model.ModelType, model.CommProfile.Value,
                                                    model.ModelParams(),
                                                    model.SupportedUIModelParams(),
                                                    model.SupportedSequenceModelParams(),
                                                    model.SupportedActivityCauses(),
                                                    model.Calibri(),
                                                    model.CcaCiaAssociations());
                clonedModel.GetValuesFrom(model);
            }
            else
            {
                clonedModel = new UndefinedDeviceModel();
            }

            return clonedModel;
        }

        private List<IDeviceModel> Clone(IEnumerable<IDeviceModel> models)
        {
            List<IDeviceModel> clonedModels = new List<IDeviceModel>();

            foreach (var model in models)
            {
                DeviceModel clonedModel = Clone(model);
                clonedModels.Add(clonedModel);
            }

            return clonedModels;
        }

        public List<IDeviceModel> GetKnownDeviceModels(string manufacturer, string type, CommunicationProfile commProfile)
        {
            throw new NotImplementedException();
        }

        public IDeviceModel Find(DeviceModelNames modelName)
        {
            throw new NotImplementedException();
        }

        public List<IDeviceModel> FilterBy(string manufacturer, string type, CommunicationProfile commProfile)
        {
            throw new NotImplementedException();
        }
    }
}