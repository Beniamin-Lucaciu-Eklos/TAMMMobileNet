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
using RETIAMM.BL.Devices.Models;

namespace RETIAMM.BL.Devices.Models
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
        public const string JanzDefaultLLSPassword = "3132333435363738";
        public const string MeterItaliaMIT0030509211602DefaultKeyT = "3432919CE168BFD1C256F42CEE6704B5";
        public const string SiconiaMIT0032014281217DefaultKeyT = "692D363B2F444C298E1729EAEE6B09CD";
        public const string SiconiaMIT0032014281217DefaultKeyC = "FBFBE4D6A3C8AC38F1F5C50D1B7C9C57";

        public const string ManufacturerFiorentini = "FIO";
        public const string ManufacturerSamgas = "SMG";
        public const string ManufacturerTexnopark= "TPG";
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

        public const string DroneKompactUser0Password = "ADMIN FIORENTINI";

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
                    .AddF(new FiorentiniHMEGsmDeviceModel())
                    .AddF(new HpMeterGsmDeviceModel())
                    .AddF(new ItronGallusCellDeviceModel())
                    .AddF(new ItronRF1sVGDeviceModel())
                    .AddF(new LandisGyr169DeviceModel())
                    .AddF(new MenowattGatewayDeviceModel())
                    .AddF(new MeterItaliaEcor4DeviceModel())
                    .AddF(new MeterItaliaEF4EG4GsmDeviceModel())
                    .AddF(new MetersitDomusNextGSMDeviceModel())
                    .AddF(new SamgasRseGsmBaseDeviceModel())
                    .AddF(new SamgasRseGsmFwDigicomDeviceModel())
                    .AddF(new SamgasRseGsmFwDigicom200OrLatestDeviceModel())
                    .AddF(new SamgasRseGsmFw301DeviceModel())
                    .AddF(new SamgasRseGsmFw302DeviceModel())
                    .AddF(new SamgasRseGsmFw500AndLatestDeviceModel())
                    .AddF(new SamgasRse169BaseDeviceModel())
                    .AddF(new SamgasRse169FwDigicomDeviceModel())
                    .AddF(new SamgasRse169FwDigicom300OrLatestDeviceModel())
                    .AddF(new SamgasRse169Fw400DeviceModel())
                    .AddF(new SamgasRse169Fw401DeviceModel())
                    .AddF(new SamgasRse169Fw402DeviceModel())
                    .AddF(new SamgasRse169Fw601OrLatestDeviceModel())
                    .AddF(new SamgasRseNBIoTBaseDeviceModel())
                    .AddF(new FiorentiniRseNBIoTGen2DeviceModel())
                    .AddF(new FiorentiniRseNBIoTGen3DeviceModel())
                    .AddF(new SiconiaNBIoTDeviceModel())
                    .AddF(new TecnosystemCuboDeviceModel())
                    .AddF(new TecnosystemPitagoraDeviceModel())
                    .AddF(new Terranova169DeviceModel())
                    .AddF(new TerranovaGatewayDeviceModel())
                    .AddF(new TiesseGatewayDeviceModel())
                    .AddF(new TecnosystemDroneKompactDeviceModel())
                    .AddF(new TexnoparkRseGsmDeviceModel())

                    .AddF(new JanzC3801R4LRFNBIoTDeviceModel())
                    .AddF(new JanzB2801R2R4LRFNBIoTDeviceModel())
#if DEBUG
                    .AddF(new TecnosystemNextDeviceModel())
                    .AddF(new MeterItaliaEcor3DeviceModel())
                    .AddF(new MetersitDomusNext169DeviceModel())
                    .AddF(new FastGeniusDeviceModel())
                    .AddF(new CPLConcordiaEGXDeviceModel())
                    .AddF(new ElgasPicoElcorG16DeviceModel())
                    .AddF(new CPLConcordiaF4DeviceModel())
                    .AddF(new CewePrometerDeviceModel())
                    .AddF(new DeDImpFcDeviceModel())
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

        public List<IDeviceModel> GetKnownDeviceModels(string manufacturer, string type, CommunicationProfile commProfile)
        {
            IEnumerable<IDeviceModel> availableModels = FilterBy(manufacturer, type, commProfile);
            return Clone(availableModels);
        }

        public List<IDeviceModel> GetKnownDeviceModels()
        {
            IEnumerable<IDeviceModel> availableModels = FilterBy(null, null, CommunicationProfile.Undefined);
            return Clone(availableModels);
        }

        public IDeviceModel Find(DeviceModelNames modelName)
        {
            return Find(modelName, DeviceModelVersions.UNDEFINED);
        }

        public IDeviceModel Find(DeviceModelNames modelName, DeviceModelVersions modelVersion)
        {
            IDeviceModel model = _knownModels.FirstOrDefault(x => x.Name == modelName && x.ModelVersion == modelVersion);
            return Clone(model);
        }

        public List<IDeviceModel> FilterBy(string manufacturer, string type, CommunicationProfile commProfile)
        {
            IEnumerable<IDeviceModel> knownModels = _knownModels;

            if (!manufacturer.IsNullOrEmpty())
                knownModels = knownModels.Where(x => x.Manufacturers.Contains(manufacturer));

            if (manufacturer == ManufacturerSamgas)
            {
                if (!type.IsNullOrEmpty())
                    knownModels = knownModels.Where(x => x.Type == type);

                if (commProfile != CommunicationProfile.Undefined)
                {
                    knownModels = knownModels.Where(x => x.CommProfile.Value == commProfile);
                }
            }

            return Clone(knownModels);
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
    }
}