using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Settings;
using RETIAMM.BL.Domain;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Security;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Security;
using RETIAMM.BL.Devices.Models;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;
using RETIAMM.Common.Security;
using System.Globalization;
using DBEnum;
using RETIAMM.Common;
using RETIAMM.Comm.Ctr.Types;

namespace RETIAMM.BL.Synchronization
{
    public static class SynchronizationHelper
    {
        public static WebServiceOutcome<AZI_AMM[]> DownloadAndSaveAziItems(IAMMServiceProxy serviceAMM)
        {
            WebServiceOutcome<AZI_AMM[]> outcome = serviceAMM.GetAZIItems();
            if (outcome.Outcome == DataOutcomes.Success)
            {
                AZIDB.DeleteAll();
                foreach (AZI_AMM aziItem in outcome.Result)
                {
                    AZI azi = new AZI()
                    {
                        IDN = aziItem.IDN,
                        IDNEX = aziItem.IDNEX,
                        CODAZI = aziItem.CODAZI,
                        DAZ = aziItem.DAZ,
                        DISCO = aziItem.DISCO,
                        PATH = aziItem.PATH,
                        FCO = aziItem.FCO
                    };

                    AZIDB.InsertOrUpdate(azi);
                }
            }

            return outcome;
        }

        public static WebServiceOutcome<OPE_AMM[]> DownloadAndSaveOpeItems(IAMMServiceProxy serviceAMM)
        {
            WebServiceOutcome<OPE_AMM[]> outcome = serviceAMM.GetOPEItems();
            if (outcome.Outcome == DataOutcomes.Success)
            {
                OPEDB.DeleteAll();
                foreach (OPE_AMM opeItem in outcome.Result)
                {
                    OPEDB.InsertOrUpdate(opeItem);
                }
            }

            return outcome;
        }

        public static WebServiceOutcome<FLATCFGNEG[]> DownloadAndSaveConfigurationItems(IAMMServiceProxy serviceAMM)
        {
            WebServiceOutcome<FLATCFGNEG[]> outcome = serviceAMM.GetFlatConfigurationItems();
            if (outcome.Outcome == DataOutcomes.Success)
            {
                CFGNEGDB.DeleteAll();

                foreach (FLATCFGNEG item in outcome.Result)
                {
                    CFGNEG cfgneg = new CFGNEG()
                    {
                        IDN = item.IDN,
                        PARAM = item.PAR,
                        VALPARAM = item.VAL
                    };
                    CFGNEGDB.Save(cfgneg);
                }
            }

            return outcome;
        }

        public static WebServiceOutcome<MDMSecurityKeys> DownloadDeviceKeys(IAMMServiceProxy serviceAMM, IDeviceIdentity identity)
        {
            WebServiceOutcome<MDMSecurityKeys> outcome = serviceAMM.GetSecurityKeys(identity);
            return outcome;
        }

        public static WebServiceOutcome DownloadAndSaveFirmwareVersionsItems(IAMMServiceProxy serviceAMM)
        {
            WebServiceOutcome outcome = new WebServiceOutcome(DataOutcomes.Success);

            List<IDeviceModel> enabledModels = new List<IDeviceModel>();
            List<AZI> aziEntries = AZIDB.LoadAll();
            aziEntries.Each(azi => enabledModels.AddRange(DeviceModelDB.GetLicensedModels(azi.IDN)));

            foreach (DeviceModelNames modelName in enabledModels.GroupBy(g => g.Name).Select(x => x.Key))
            {
                WebServiceOutcome<MDMFirmware[]> outcomeFirmware = serviceAMM.GetFirmwareListAvailable(modelName.GetWSValue());
                if (outcomeFirmware.Outcome == DataOutcomes.Success)
                {
                    FirmwareVersionDB.Delete(modelName);

                    foreach (MDMFirmware firmwareItem in outcomeFirmware.Result)
                    {
                        FirmwareVersionDB.Save(firmwareItem);
                    }
                }
                else
                {
                    outcome = new WebServiceOutcome(outcomeFirmware.Outcome, outcomeFirmware.Exception);
                    break;
                }
            }

            return outcome;
        }

        public static WebServiceOutcome<FirmwareVersion> DownloadAndSaveToStoreFirmwareVersionItem(IAMMServiceProxy serviceAMM, DeviceModelNames modelName, string fileName)
        {
            WebServiceOutcome<MDMFirmware> outcome = serviceAMM.GetFirmware(fileName);
            if (outcome.Outcome == DataOutcomes.Success)
            {
                FirmwareVersionsFolderManager mgr = new FirmwareVersionsFolderManager();
                mgr.AcquireFile(serviceAMM.UserContext.IDN, modelName, fileName, outcome.Result.DAT);
                FirmwareVersion firmwareItem = outcome.Result;
                firmwareItem.AssignImageFileInfos(serviceAMM.UserContext.IDN, modelName);
                return new WebServiceOutcome<FirmwareVersion>(DataOutcomes.Success, firmwareItem);
            }
            else
                return new WebServiceOutcome<FirmwareVersion>(outcome.Outcome, outcome.Exception);
        }

        public static WebServiceOutcome UploadOfflineManagementFrameCounter(IAMMServiceProxy serviceAMM, IDeviceIdentity identity)
        {
            WebServiceOutcome outcome = serviceAMM.SetOfflineManagementFrameCounter(identity);
            return outcome;
        }

        public static WebServiceOutcome<List<PreProtectedInfo>> DownloadPreProtectedForEnableImageTransfer(IAMMServiceProxy serviceAMM, IDeviceIdentity identity, string fileName)
        {
            WebServiceOutcome<PreProtectedManagementCommandFrame[]> outcome = serviceAMM.BuildPreProtectedManagementCommand(identity, fileName);
            if (outcome.Outcome == DataOutcomes.Success && outcome.Result != null)
            {
                var enableTransferMessages = new List<PreProtectedInfo>();
                foreach (var ppmcf in outcome.Result)
                {
                    enableTransferMessages.Add(new PreProtectedInfo(ppmcf.Command, ppmcf.IndexFC));
                }

                return new WebServiceOutcome<List<PreProtectedInfo>>(DataOutcomes.Success, enableTransferMessages);
            }
            else
                return new WebServiceOutcome<List<PreProtectedInfo>>(outcome.Outcome, outcome.Exception);
        }

        public static WebServiceOutcome<ATC_AMM[]> DownloadAndSaveATC(IAMMServiceProxy serviceAMM)
        {
            WebServiceOutcome<ATC_AMM[]> outcome = serviceAMM.GetATCList();
            if (outcome.Outcome == DataOutcomes.Success)
            {
                ATCDB.DeleteAll();

                foreach (ATC_AMM item in outcome.Result)
                {
                    if (item.TATC >= 0)
                    {
                        ATC atc = new ATC()
                        {
                            IDN = item.IDN,
                            KATC = item.KATC,
                            DESA = item.DESA,
                            TATC = Convert.ToInt16(item.TATC)
                        };
                        ATCDB.Save(atc);
                    }
                    else
                        TULogger.WriteError(new ArgumentNullException("Invalid TACT (null) in KATC=" + item.KATC));
                }
            }

            return outcome;
        }

        public static WebServiceOutcome<SHUCAR_AMM[]> DownloadAndSaveSHUCAR(IAMMServiceProxy serviceAMM)
        {
            WebServiceOutcome<SHUCAR_AMM[]> outcome = serviceAMM.GetSHUCARList();
            if (outcome.Outcome == DataOutcomes.Success)
            {
                SHUCARDB.DeleteAll();

                foreach (SHUCAR_AMM item in outcome.Result)
                {
                    SHUCAR shucar = new SHUCAR()
                    {
                        IDN = item.IDN,
                        COST = DBEnum<Costruttore>.GetName(item.COST),
                        IDCARSH = item.IDCARSH,
                        DESS = item.DESS
                    };
                    SHUCARDB.Save(shucar);
                }
            }

            return outcome;
        }
    }
}