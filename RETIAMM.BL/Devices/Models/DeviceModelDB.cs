using RETIAMM.BL.Devices.Models.Helpers;
using RETIAMM.BL.Settings;
using RETIAMM.Common;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using SimpleOrm;
using System.Collections.Generic;
using System.Linq;

namespace RETIAMM.BL.Devices.Models
{
    public static class DeviceModelDB
    {
        public static readonly PROTValues MeaningfulProtocolForSerialNumberAcknowledgement = PROTValues.DLMS;

        public static IDeviceModel FindKnownModelOrUndefined(string serialNumber, PROTValues protocol)
        {
            IDeviceModel model = null;

            model = FindKnownModelsBy(serialNumber, null, null, null, protocol).FirstOrDefault();

            return model ?? new UndefinedDeviceModel();
        }

        public static List<IDeviceModel> FindKnownModelsBy(IDeviceIdentity desiredIdentity)
        {
            return FindKnownModelsBy(desiredIdentity.SerialNumber.Value, desiredIdentity.NonMetrologicalFirmwareVersion.Value, desiredIdentity.DeviceID.Value, desiredIdentity.ManufacturerID.Value, desiredIdentity.Model.Protocol);
        }

        public static List<IDeviceModel> FindKnownModelsBy(string serialNumber, string nonMetrologicalFirmwareVersion, string deviceID, string manufacturerID, PROTValues protocol)
        {
            List<IDeviceModel> matchedModels = new List<IDeviceModel>();

            switch (protocol)
            {
                case PROTValues.DLMS:
                    matchedModels.AddRange(FindDLMSKnownModelsBy(serialNumber, deviceID));
                    break;

                case PROTValues.CTR:
                    matchedModels.AddRange(FindCTRKnownModelsBy(deviceID, manufacturerID));
                    break;

                case PROTValues.IEC21:
                    matchedModels.AddRange(FindIEC21KnownModelsBy(nonMetrologicalFirmwareVersion));
                    break;

                default:
                    IEnumerable<IDeviceModel> allModels = KnownDeviceModels.Instance.GetKnownDeviceModels();
                    IEnumerable<IDeviceModel> sameProtocolModels = ExtractModelsWithProtocol(protocol, allModels);
                    foreach (IDeviceModel model in sameProtocolModels)
                    {
                        matchedModels.Add(model);
                    }
                    break;
            }

            return matchedModels;
        }

        private static List<IDeviceModel> FindDLMSKnownModelsBy(string serialNumber, string deviceID)
        {
            List<IDeviceModel> matchedModels = new List<IDeviceModel>();

            if (!serialNumber.IsNullOrEmpty())
            {
                LdnSystemTitle systemTitle = new LdnSystemTitle();
                systemTitle.SetValue(serialNumber);

                IEnumerable<IDeviceModel> allModels = KnownDeviceModels.Instance.GetKnownDeviceModels();
                IEnumerable<IDeviceModel> dlmsModels = ExtractModelsWithProtocol(PROTValues.DLMS, allModels);
                IEnumerable<IDeviceModel> sameManufacturerModels = ExtractModelsWithManufacturer(systemTitle.ManufacturerID, dlmsModels);

                foreach (IDeviceModel model in sameManufacturerModels)
                {
                    if (model.Name == DeviceModelNames.UNDEFINED)
                        continue;

                    bool isModelFound = false;

                    if (model.Name == DeviceModelNames.SAMGAS_RSE_GSM
                        || model.Name == DeviceModelNames.SAMGAS_RSE_169
                        || model.Name == DeviceModelNames.SAMGAS_RSE_NBIOT)
                    {
                        isModelFound = (model.Name == DeviceModelNames.SAMGAS_RSE_NBIOT && SamgasRSEHelper.IsSamgasRseNBIoT(serialNumber))
                                        || (model.Name != DeviceModelNames.SAMGAS_RSE_NBIOT && SamgasRSEHelper.IsSameModel(model, serialNumber));
                    }
                    else if (model.Name == DeviceModelNames.TEXNOPARK_RSE_GSM)
                    {
                        isModelFound = TexnoparkRSEHelper.IsTexnoparkRseGSM(serialNumber);
                    }
                    else if (model.Name == DeviceModelNames.FIORENTINI_HME_GSM)
                    {
                        isModelFound = FiorentiniHelper.IsFiorentiniHMEGsm(serialNumber);
                    }
                    else if (model.Name == DeviceModelNames.ITRON_GALLUS_CELL || model.Name == DeviceModelNames.ITRON_RF1_SVG)
                    {
                        isModelFound = ItronHelper.IsSameModel(model, serialNumber);
                    }
                    else if (model.Name == DeviceModelNames.TERRANOVA_169 || model.Name == DeviceModelNames.TERRANOVA_GATEWAY)
                    {
                        isModelFound = TerranovaHelper.IsSameModel(model, serialNumber);
                    }
                    else if (model.Name == DeviceModelNames.JANZ_C3801R4LRF_NBIOT || model.Name == DeviceModelNames.JANZ_B2801R2R4LRF_NBIOT)
                    {
                        isModelFound = JanzHelper.IsSameModel(model, deviceID);
                    }
                    else
                    {
                        bool unableToEvaluateNothingButManufacturerID = true;
                        isModelFound = unableToEvaluateNothingButManufacturerID;
                    }

                    if (isModelFound)
                        matchedModels.Add(model);
                }
            }

            return matchedModels;
        }

        private static List<IDeviceModel> FindCTRKnownModelsBy(string deviceID, string manufacturerID)
        {
            List<IDeviceModel> matchedModels = new List<IDeviceModel>();

            IEnumerable<IDeviceModel> allModels = KnownDeviceModels.Instance.GetKnownDeviceModels();
            IEnumerable<IDeviceModel> ctrModels = ExtractModelsWithProtocol(PROTValues.CTR, allModels);

            foreach (IDeviceModel model in ctrModels)
            {
                if (CTRModelsHelper.IsMatched(model, manufacturerID, deviceID))
                    matchedModels.Add(model);
            }

            return matchedModels;
        }

        private static List<IDeviceModel> FindIEC21KnownModelsBy(string nonMetrologicalFirmwareVersion)
        {
            List<IDeviceModel> matchedModels = new List<IDeviceModel>();

            IEnumerable<IDeviceModel> allModels = KnownDeviceModels.Instance.GetKnownDeviceModels();
            IEnumerable<IDeviceModel> iec21Models = ExtractModelsWithProtocol(PROTValues.IEC21, allModels);

            foreach (IDeviceModel model in iec21Models)
            {
                if (nonMetrologicalFirmwareVersion.IsNullOrEmpty()
                     || ((model.Name == DeviceModelNames.METERSIT_DOMUSNEXT_GSM_IEC
                     || model.Name == DeviceModelNames.METERSIT_DOMUSNEXT_169_IEC)
                     && (MetersitDomusNextHelper.GetModelByFirmwareVersion(nonMetrologicalFirmwareVersion) == model.Name)))
                    matchedModels.Add(model);
            }

            return matchedModels;
        }

        private static IEnumerable<IDeviceModel> ExtractModelsWithProtocol(PROTValues protocol, IEnumerable<IDeviceModel> source)
        {
            var sameProtocolModels = source.Where(model => model.Name != DeviceModelNames.UNDEFINED
                                                    && model.Protocol == protocol);
            return sameProtocolModels;
        }

        private static IEnumerable<IDeviceModel> ExtractModelsWithManufacturer(string manufacturer, IEnumerable<IDeviceModel> source)
        {
            var sameManufacturerModels = source.Where(model => model.Name != DeviceModelNames.UNDEFINED
                                                          && model.Manufacturers.Contains(manufacturer));
            return sameManufacturerModels;
        }

        public static bool IsModelLicensed(string idn, IDeviceModel model, string serialNumber, string nonMetrologicalFirmwareVersion)
        {
            bool isLicensed = false;

            if (model != null)
            {
                if (serialNumber.IsNullOrEmpty())
                    return true; //nel dubbio non blocchiamo, vedi dispositivi CTR

                if (model.Name == DeviceModelNames.METERSIT_DOMUSNEXT_GSM_IEC
                    || model.Name == DeviceModelNames.METERSIT_DOMUSNEXT_169_IEC)
                {
                    if (MetersitDomusNextHelper.IsSameModel(model, nonMetrologicalFirmwareVersion) || nonMetrologicalFirmwareVersion.IsNullOrEmpty())
                    {
                        Calibro calibro = MetersitDomusNextHelper.GetCalibroBySerialNumber(serialNumber);
                        if (calibro != Calibro.Undefined)
                        {
                            if (model.CommProfile.Value == CommunicationProfile.PP4)
                            {
                                if (calibro <= Calibro.G6)
                                {
                                    isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                                    .Where(x => x == KnownSoftwareModules.DIP)
                                                    .Count() > 0;
                                }
                                else if (calibro > Calibro.G6 && calibro <= Calibro.G40)
                                {
                                    isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                                    .Where(x => x == KnownSoftwareModules.D10)
                                                    .Count() > 0;
                                }
                            }
                            else
                            {
                                if (calibro <= Calibro.G6)
                                {
                                    isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                                    .Where(x => x == KnownSoftwareModules.DIM)
                                                    .Count() > 0;
                                }
                                else if (calibro > Calibro.G6 && calibro <= Calibro.G40)
                                {
                                    isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                                    .Where(x => x == KnownSoftwareModules.D10)
                                                    .Count() > 0;
                                }

                            }
                        }
                        else
                            isLicensed = true;
                    }
                }
                else if (model.Name == DeviceModelNames.SAMGAS_RSE_169 || model.Name == DeviceModelNames.SAMGAS_RSE_GSM || model.Name == DeviceModelNames.SAMGAS_RSE_NBIOT)
                {
                    if ((model.Name == DeviceModelNames.SAMGAS_RSE_NBIOT && SamgasRSEHelper.IsSamgasRseNBIoT(serialNumber)) || (model.Name != DeviceModelNames.SAMGAS_RSE_NBIOT && SamgasRSEHelper.IsSameModel(model, serialNumber)))
                    {
                        isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                        .Where(x => model.DeviceModules.Contains(x))
                                        .Count() > 0;
                    }
                }
                else if (model.Name == DeviceModelNames.FIORENTINI_HME_GSM)
                {
                    if (FiorentiniHelper.IsSameModel(model, serialNumber))
                    {
                        isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                        .Where(x => model.DeviceModules.Contains(x))
                                        .Count() > 0;
                    }
                }
                else if (model.Name == DeviceModelNames.TEXNOPARK_RSE_GSM)
                {
                    if (TexnoparkRSEHelper.IsSameModel(model, serialNumber))
                    {
                        isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                        .Where(x => model.DeviceModules.Contains(x))
                                        .Count() > 0;
                    }
                }
                else if (model.Name == DeviceModelNames.ITRON_GALLUS_CELL || model.Name == DeviceModelNames.ITRON_RF1_SVG)
                {
                    if (ItronHelper.IsSameModel(model, serialNumber))
                    {
                        isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                        .Where(x => model.DeviceModules.Contains(x))
                                        .Count() > 0;
                    }
                }
                else
                {
                    //verifico solo di avere i moduli sw associati al modello
                    isLicensed = CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                                               .Where(x => model.DeviceModules.Contains(x))
                                                               .Count() > 0;
                }
            }

            return isLicensed;
        }

        public static IEnumerable<IDeviceModel> GetLicensedModels(string idn)
        {
            return GetLicensedModels(idn, null, null, CommunicationProfile.Undefined);
        }

        private static IEnumerable<IDeviceModel> GetLicensedModels(string idn, string manufacturer, string type, CommunicationProfile commProfile)
        {
            List<IDeviceModel> knownModels = KnownDeviceModels.Instance.GetKnownDeviceModels(manufacturer, type, commProfile);
            return FilterByLicensedModels(idn, knownModels);
        }

        public static IEnumerable<IDeviceModel> FilterByLicensedModels(string idn, List<IDeviceModel> models)
        {
            Dictionary<DeviceModelNames, IDeviceModel> filteredModels = new Dictionary<DeviceModelNames, IDeviceModel>();

            List<string> authorizedModules = GetAuthorizedModules(idn);
            foreach (string authorizedModule in authorizedModules)
            {
                foreach (IDeviceModel model in models)
                    if (model.DeviceModules.Contains(authorizedModule) && !filteredModels.ContainsKey(model.Name))
                        filteredModels.Add(model.Name, model);
            }

            return filteredModels.Values;
        }

        private static List<string> GetAuthorizedModules(string idn)
        {
            List<string> activeModules;

            if (!Contracts.RETIAMMDebug.DEBUG_ENABLE_ALL_SOFTWARE_MODULES)
            {
                activeModules = CFGNEGDB.SearchFor(idn)
                                                .Where(x => KnownSoftwareModules.Instance.Contains(x.PARAM) && x.VALPARAM == true.BoolToXString())
                                                .Select(x => x.PARAM).ToList();
            }
            else
            {
                activeModules = KnownSoftwareModules.Instance.ToList();
            }

            return activeModules;
        }
    }
}