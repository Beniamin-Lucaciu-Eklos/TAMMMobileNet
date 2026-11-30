using BLResources = RETIAMM.Resources.BL.Resources;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using RETIAMM.BL.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.Export;
using RETIAMM.Common;
using System.Globalization;
using RETIAMM.Contracts.WorkOrder;
using DBEnum;
using System.IO;
using RETIAMM.Comm.Helpers;
using RETIAMM.BL.Import;
using RETIAMM.Contracts.Security;
using RETIAMM.BL.Security;
using RETIAMM.BL.Devices.Models;
using RETIAMM.Common.Devices;
using RETIAMM.Common.Security;
using RETIAMM.Contracts;
using RETIAMM.BL.Domain;
using System.Diagnostics;

namespace RETIAMM.BL.App2App
{
    public class App2AppInfo
    {
        public readonly DeviceActivityCauses CauForImportedParams = DeviceActivityCauses.ReadDiagnostics;

        public void Load(string defaultOutputPath, string wfaCode, string userName, string password, string activityCausesCsvList,
                            string serialNumber, string pdr, string odlPathFileName, string outputPathFileName,
                            string simPin, string simTel, string apn, string apnUser, string apnPassword)
        {
            /*if (!Debugger.IsAttached)
                Debugger.Launch();
            else
                Debugger.Break();*/
            try
            {
                Status = new App2AppStatus(App2AppStatusValues.Complete, null);
                ParametersData = new App2AppParametersData(defaultOutputPath, odlPathFileName, outputPathFileName);

                AcquireWfaCode(wfaCode);
                if (Status.Result != App2AppStatusValues.Complete)
                    return;

                AcquireIdnUserNameAndPassword(userName, password);
                if (Status.Result != App2AppStatusValues.Complete)
                    return;

                AcquireLicenses(ParametersData.Idn);
                if (Status.Result != App2AppStatusValues.Complete)
                    return;

                AcquireFlatModeOptionalData(serialNumber, pdr, activityCausesCsvList, simPin, simTel, apn, apnUser, apnPassword);
                if (Status.Result != App2AppStatusValues.Complete)
                    return;

                CheckMode();
                if (Status.Result != App2AppStatusValues.Complete)
                    return;

                if (ParametersData.Mode == App2AppMode.XmlMode)
                    SetupWorkOrderInXmlMode();
                else
                    SetupWorkOrderInFlatMode();

                Status.SetValues(App2AppStatusValues.Uncomplete, BLResources.MessageIntegrationIncompleteWorkOrder);
            }
            catch (ImportException ex)
            {
                TULogger.WriteError(ex);
                Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters, ex.Message);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                Status.SetValues(App2AppStatusValues.FatalError, ex.Message);
            }
            finally
            {
                try
                {
                    if (WorkOrder == null)
                        SetupWorkOrderInFlatMode();
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    //intentionally not rethrown
                }
            }
        }

        private void AcquireWfaCode(string wfaCode)
        {
            ParametersData.WFACode = wfaCode;

            if (ParametersData.WFACode.IsNullOrWhiteSpace())
            {
                Status.SetValues(App2AppStatusValues.Inapplicable,
                                    string.Format(BLResources.MessageIntegrationErrorWrongParametersMask,
                                                    DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.WFACode),
                                                    null));
            }
            else if (!CFGNEGDB.WorkForceWFACodeValid(ParametersData.WFACode))
            {
                Status.SetValues(App2AppStatusValues.InvalidIntegrationCode,
                                    string.Format(BLResources.MessageIntegrationErrorInvalidIntegrationCodeMask, ParametersData.WFACode));
            }
        }

        private void AcquireIdnUserNameAndPassword(string username, string password)
        {
            ParametersData.Username = username;
            ParametersData.Password = password;

            if (ParametersData.Username.IsNullOrWhiteSpace())
            {
                Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters,
                                    string.Format(BLResources.MessageIntegrationErrorWrongParametersMask,
                                                    DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.Username), null));
            }
            else
            {
                var ope = OPEDB.LoadBy(ParametersData.Username);
                if (ope == null)
                {
                    Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters,
                                    string.Format(BLResources.MessageIntegrationErrorWrongParametersMask,
                                                    DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.Username), null));
                }
                else
                {
                    ParametersData.Idn = ope.IDN;

                    if (ParametersData.Password.IsNullOrWhiteSpace())
                        Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters,
                                            string.Format(BLResources.MessageIntegrationErrorWrongParametersMask,
                                                            DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.Password), null));
                }
            }
        }

        private void AcquireLicenses(string idn)
        {
            if (!CFGNEGDB.IsWorkForceModuleEnabled(idn) || !TSMActivationHelper.IsTSMActivated())
            {
                Status.SetValues(App2AppStatusValues.MissingLicence, BLResources.MessageIntegrationErrorMissingLicense);
            }
        }

        private void AcquireFlatModeOptionalData(string serialNumber, string pdr, string activityCausesCsvList,
                                                    string simPin, string simTel,
                                                    string apn, string apnUser, string apnPassword)
        {
            ParametersData.SerialNumber = serialNumber;

            if (!RETIAMMDebug.DEBUG_PRESELECT_MODEL)
                ParametersData.ModelName = DeviceModelDB.FindKnownModelOrUndefined(ParametersData.SerialNumber, DeviceModelDB.MeaningfulProtocolForSerialNumberAcknowledgement).Name;
            else
                ParametersData.ModelName = RETIAMMDebug.DebugPreselectedModel;

            ParametersData.MeteringPointID = pdr;

            ParametersData.ActivityCausesCsvList = activityCausesCsvList;

            string[] cauEntries = ParametersData.ActivityCausesCsvList.With(x => x.Split(new string[] { "," }, StringSplitOptions.RemoveEmptyEntries), new string[] { });
            foreach (string cauEntry in cauEntries)
            {
                DeviceActivityCauses cau;
                if (DBEnum<DeviceActivityCauses>.TryParseDBValue(cauEntry.Trim(), out cau))
                {
                    ParametersData.ActivityCauses.Add(cau);
                }
                else
                {
                    Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters,
                                        string.Format(BLResources.MessageIntegrationErrorWrongParametersMask,
                                                        DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.ActivityCause), cauEntry));
                    break;
                }
            }

            ParametersData.SimPin = simPin;
            ParametersData.SimTel = simTel;
            ParametersData.Apn = apn;
            ParametersData.ApnUser = apnUser;
            ParametersData.ApnPassword = apnPassword;
        }

        private void CheckMode()
        {
            if (ParametersData.Mode == App2AppMode.XmlMode)
            {
                if (ParametersData.ActivityCauses.Count > 0)
                {
                    Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters,
                                        string.Format(BLResources.MessageIntegrationErrorTooManyParametersMask,
                                                        DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.ActivityCause),
                                                        ParametersData.ActivityCausesCsvList));
                    return;
                }

                if (ParametersData.HasSerialNumber)
                {
                    Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters,
                                        string.Format(BLResources.MessageIntegrationErrorTooManyParametersMask,
                                                        DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.SerialNumber),
                                                        ParametersData.SerialNumber));
                    return;
                }

                if (ParametersData.HasMeteringPointID)
                {
                    Status.SetValues(App2AppStatusValues.WrongXmlFileOrParameters,
                                        string.Format(BLResources.MessageIntegrationErrorTooManyParametersMask,
                                                        DBEnum<CommandLineArg>.GetDBValue(CommandLineArg.Pdr),
                                                        ParametersData.MeteringPointID));
                    return;
                }
            }
        }

        private void SetupWorkOrderInFlatMode()
        {
            IDeviceModel model = KnownDeviceModels.Instance.GetKnownDeviceModel(ParametersData.ModelName);
            DeviceIdentity identity = new DeviceIdentity(ParametersData.Idn, model);

            identity.SerialNumber.SetValue(ParametersData.SerialNumber);
            SpecifiedSerialNumber = ParametersData.SerialNumber;

            identity.MeteringPointID.SetValue(ParametersData.MeteringPointID);
            SpecifiedMeteringPointID = ParametersData.MeteringPointID;

            WorkOrder = BLWorkOrder.Create<App2AppWorkOrder>(ParametersData.Idn, ParametersData.Username, identity);
            WorkOrder.Parent = this;
            WorkOrder.OdlValues.SimPin.SetValue(ParametersData.SimPin);
            WorkOrder.OdlValues.SimTelephoneNumber.SetValue(ParametersData.SimTel);
            WorkOrder.OdlValues.Apn.SetValue(ParametersData.Apn);
            WorkOrder.OdlValues.ApnUsn.SetValue(ParametersData.ApnUser);
            WorkOrder.OdlValues.ApnPwd.SetValue(ParametersData.ApnPassword);

            SpecifiedModelName = WorkOrder.Device.Model.Name;

            if (identity.Model.Name != DeviceModelNames.UNDEFINED)
            {
                IDeviceKeys keysDefault = DeviceKeys.Create(identity.Model);
                WorkOrder.UpdateKeys(keysDefault);
            }


            foreach (var activityCause in ParametersData.ActivityCauses)
            {
                WorkOrder.CreateActivityIfNeeded(activityCause);
            }

            WorkOrder.Activities.Each(x => x.IsMandatory = true);
        }

        private void SetupWorkOrderInXmlMode()
        {
            WorkOrder = BLWorkOrder.Import<App2AppWorkOrder>(ParametersData.Idn, ParametersData.Username, ParametersData.ODLPathFileName,
                                                                RETIAMMSettings.Instance.DataTemplatePath, CauForImportedParams);

            SpecifiedSerialNumber = WorkOrder.SerialNumber.Value;
            SpecifiedMeteringPointID = WorkOrder.MeteringPointID.Value;
            SpecifiedModelName = WorkOrder.Device.Model.Name;

            if (WorkOrder.Device.Model.Name != DeviceModelNames.UNDEFINED)
            {
                IDeviceKeys defaultKeys = DeviceKeys.Create(WorkOrder.Device.Model);
                WorkOrder.UpdateKeys(defaultKeys);
            }

            WorkOrder.Parent = this;

            IDeviceActivity activityForImportedParams = WorkOrder[CauForImportedParams];

            foreach (var activity in WorkOrder.Activities)
            {
                if (activity.CAU != CauForImportedParams)
                {
                    activity.DB.GetValuesFrom(activityForImportedParams.DB);
                }
            }

            WorkOrder.Activities.Each(x => x.IsMandatory = true);
        }

        public App2AppWorkOrder WorkOrder { get; private set; }

        public string SpecifiedSerialNumber { get; private set; }

        public bool HasSpecifiedSerialNumber { get { return !SpecifiedSerialNumber.IsNullOrWhiteSpace(); } }

        public bool IsSerialNumberExpected(string serialNumber)
        {
            bool isSerialNumberExpected = !HasSpecifiedSerialNumber
                                            || (!serialNumber.IsNullOrEmpty()
                                                && serialNumber.Length >= 6
                                                && SpecifiedSerialNumber.Contains(serialNumber));
            return isSerialNumberExpected;
        }

        public string SpecifiedMeteringPointID { get; private set; }

        public bool HasSpecifiedMeteringPointID { get { return !SpecifiedMeteringPointID.IsNullOrWhiteSpace(); } }

        public bool IsMeteringPointIDExpected(string meteringPointID)
        {
            return !HasSpecifiedMeteringPointID || SpecifiedMeteringPointID == meteringPointID;
        }

        public DeviceModelNames SpecifiedModelName { get; internal set; }

        public bool HasSpecifiedModel { get { return SpecifiedModelName != DeviceModelNames.UNDEFINED; } }

        public bool CanChangeDevice { get { return !HasSpecifiedSerialNumber && !HasSpecifiedModel; } }

        public bool AreActivitiesSupportedByModel(IDeviceModel model)
        {
            bool areSupported = false;

            if (model != null && WorkOrder != null)
            {
                areSupported = WorkOrder.Activities.All(x => model.Supports(x.CAU));
            }

            return areSupported;
        }

        public App2AppStatus Status { get; private set; }

        public bool IsApplicable { get { return Status.Result != App2AppStatusValues.Inapplicable; } }

        public App2AppParametersData ParametersData { get; private set; }

        public void ProduceOutputIfNeeded()
        {
            if (IsApplicable)
            {
                WorkOrderOutcomeV1 workOrderOutcome = new WorkOrderOutcomeV1(WorkOrder.Organizer, Status);

                workOrderOutcome.Organizer.DeviceInfo.Manufacturer = WorkOrder.Device.Model.ManufacturerDescription.ToString();
                workOrderOutcome.Organizer.DeviceInfo.Model = ContractsResources.GetLocalizedDeviceModelName(WorkOrder.Device.Model.Name);
                workOrderOutcome.Organizer.DeviceInfo.Digits = WorkOrder.Device.Model.VolumeIntegerDigits;

                var diagnosticsActivity = WorkOrder.Activities.FirstOrDefault(x => x.CAU == DeviceActivityCauses.ReadDiagnostics);
                if (diagnosticsActivity != null)
                {
                    workOrderOutcome.Organizer.Billing.ReadingsDate = diagnosticsActivity.StartDate.PackDateTimeyyyyMMddHHmm();
                    if (WorkOrder.Device.VB.IsValid)
                        workOrderOutcome.Organizer.Billing.VB = WorkOrder.Device.VB.Value.ToString(CultureInfo.InvariantCulture);
                    if (WorkOrder.Device.VM.IsValid)
                        workOrderOutcome.Organizer.Billing.VM = WorkOrder.Device.VM.Value.ToString(CultureInfo.InvariantCulture);
                }

                foreach (var activity in WorkOrder.Activities)
                {
                    WorkOrderActivityOutcomeV1 outcome = new WorkOrderActivityOutcomeV1(activity);
                    workOrderOutcome.Organizer.Activities.Add(outcome);
                }

                string destinationPathFileName;

                if (!ParametersData.OutputPathFilename.IsNullOrEmpty())
                {
                    destinationPathFileName = ParametersData.OutputPathFilename;
                }
                else
                {
                    destinationPathFileName = WorkOrder.Organizer.CODPRA;

                    if (destinationPathFileName.IsNullOrWhiteSpace())
                    {
                        if (!WorkOrder.SerialNumber.IsNullOrWhiteSpace())
                            destinationPathFileName = string.Format("{0}_{1}", WorkOrder.SerialNumber.Value, DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture));
                        else
                            destinationPathFileName = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                    }

                    destinationPathFileName += ".xml";
                }

                if (Path.GetDirectoryName(destinationPathFileName).IsNullOrEmpty())
                {
                    destinationPathFileName = Path.Combine(ParametersData.DefaultOutputPath, destinationPathFileName);
                }

                WorkOrderOutcomeExporter.ExportToXmlFile(workOrderOutcome, destinationPathFileName);
            }
        }
    }
}