using RETIAMM.BL.Devices.Models;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Comm;
using RETIAMM.Contracts.Apm;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Security;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Common.Extensions;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.BL.Devices.Models.Helpers;
using RETIAMM.Common;

namespace RETIAMM.Device
{
    public class DeviceDetectionChecker
    {
        public DeviceDetectionChecker(string title, DeviceCommContextHolder holder, IDeviceModel model, IDeviceKeys keys, bool canChangeDeviceModel)
        {
            Title = title;
            Holder = holder;
            WorkOrder = BLWorkOrder.Create<BLWorkOrder>(App.UserContext.IDN, App.UserContext.KOP, null);
            Device.Model.GetValuesFrom(model);
            Device.Keys.GetValuesFrom(keys);
            Device.CanChangeDeviceModel = canChangeDeviceModel;
        }

        public bool DetectDevice()
        {
            ITask<Exception> tIdentify = DeviceActivityTaskFactory.CreateForIdentifying(Holder.Context.Adapter);
            ITaskResult<Exception> identifyResult = ProgressDialog.Execute(Title, tIdentify);
            if (identifyResult.Canceled)
            {
                Device.CommSessionData.IdentificationCanceled = true;
                return false;
            }
            else if (identifyResult.Exception != null)
            {
                TULogger.WriteError("IDENTIFICATION ERROR: {0}", identifyResult.Exception);
                MessageBoxEx.ShowError(identifyResult.Exception, Title);
                return false;
            }

            return true;
        }

        public bool LoadAndCheckKnownMatchingModels()
        {
            KnownMatchingModels = DeviceModelDB.FindKnownModelsBy(Device);
            if (!HasKnownMatchingModels)
            {
                string message = string.Format(ResourcesHelper.FindResourceString("MessageErrorUnknowDetectedDeviceModel"), DetectedSerialNumberForMessage);
                TULogger.WriteError("IDENTIFICATION ERROR: {0}", message);
                MessageBoxEx.ShowError(message, Title);
                return false;
            }

            return true;
        }

        public bool LoadAndCheckLicensedModels()
        {
            LicensedModels = DeviceModelDB.FilterByLicensedModels(Device.Idn, KnownMatchingModels);
            if (!HasLicensedModels)
            {
                string message = string.Format(ResourcesHelper.FindResourceString("DeviceWithoutSoftwareLicenseMask"), DetectedSerialNumberForMessage);
                TULogger.WriteError("IDENTIFICATION ERROR: {0}", message);
                MessageBoxEx.ShowError(message, Title);
                return false;
            }

            return true;
        }

        public bool ApplyVersioningIfNeeded(out IDeviceModel newVersionedModel)
        {
            newVersionedModel = null;

            if (!Device.Model.SupportVersioning)
                return false;


            bool isSuccess = true;

            IDeviceModel model = Device.Model;

            if (model.Name == DeviceModelNames.SAMGAS_RSE_GSM || model.Name == DeviceModelNames.SAMGAS_RSE_169 || model.Name == DeviceModelNames.SAMGAS_RSE_NBIOT)
            {
                isSuccess = SamgasRSEHelper.ApplyVersioningIfNeeded(Device, out newVersionedModel);
            }

            return isSuccess && newVersionedModel != null;
        }

        public bool CheckIfModelExpected(IdentifyReason identifyReason, out IDeviceModel newChosenModel)
        {
            newChosenModel = null;
            bool isSuccess = true;
            DeviceModelNames desiredModelName;

            if (App.App2App.IsApplicable && App.App2App.HasSpecifiedModel)
            {
                desiredModelName = App.App2App.WorkOrder.Device.Model.Name;
            }
            else
            {
                desiredModelName = Device.Model.Name;
            }

            IDeviceModel licensedModel = LicensedModels.FirstOrDefault(x => x.Name == desiredModelName && x.ModelVersion == DeviceModelVersions.UNDEFINED);
            if (licensedModel == null)
            {
                licensedModel = LicensedModels.First();

                if ((App.App2App.IsApplicable
                        && App.App2App.HasSpecifiedModel
                        && Device.Model.Name != licensedModel.Name)
                    || !Device.CanChangeDeviceModel)
                {
                    isSuccess = false;
                    string message = string.Format(ResourcesHelper.FindResourceString("MessageErrorMismatchedDetectedDeviceModelMask"),
                                                    ContractsResources.GetLocalizedDeviceModelName(licensedModel.Name),
                                                    ContractsResources.GetLocalizedDeviceModelName(Device.Model.Name));
                    TULogger.WriteError("IDENTIFICATION ERROR: {0}", message);
                    MessageBoxEx.ShowError(message, Title);
                }
                else
                {
                    if (identifyReason == IdentifyReason.Detect)
                    {
                        string message = string.Format(ResourcesHelper.FindResourceString("MessageWarningMismatchedDetectedDeviceModelContinueMask"),
                                                    ContractsResources.GetLocalizedDeviceModelName(licensedModel.Name),
                                                    ContractsResources.GetLocalizedDeviceModelName(desiredModelName));
                        isSuccess = MessageBoxEx.ShowQuestion(message, Title) == MessageBoxResult.Yes;
                        if (isSuccess)
                            newChosenModel = licensedModel;
                    }
                    else
                    {
                        isSuccess = false;
                        string message = ResourcesHelper.FindResourceString("MessageStopDeviceModel");
                        TULogger.WriteError("IDENTIFICATION ERROR: {0}", message);
                        MessageBoxEx.ShowError(message, Title);
                    }
                }
            }

            return isSuccess;
        }

        public bool ReadFirmwareVersionsIfNeeded()
        {
            if (Device.Model.Supports(ModelParam.IDENTIFICATION_BY_FIRMWARE_VERSION))
            {
                IDeviceActivity activityReadFirmware = WorkOrder.CreateTemporaryActivity(DeviceActivityCauses.ReadDiagnostics);
                activityReadFirmware.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);

                ITask<Exception> tReadFirmware = DeviceActivityTaskFactory.CreateForReadingFirmwareOrDefault(activityReadFirmware, Holder.Context.Adapter);

                if (tReadFirmware != null)
                {
                    ITaskResult<Exception> readFirmwareResult = ProgressDialog.Execute(Title, tReadFirmware);
                    if (readFirmwareResult.Canceled)
                    {
                        Device.CommSessionData.IdentificationCanceled = true;
                        return false;
                    }
                    else if (readFirmwareResult.Exception != null)
                    {
                        TULogger.WriteError("IDENTIFICATION ERROR: {0}", readFirmwareResult.Exception.Message);
                        MessageBoxEx.ShowError(readFirmwareResult.Exception, Title);
                        return false;
                    }
                }
            }

            return true;
        }

        public bool CheckSoftwareModules()
        {
            if (!DeviceModelDB.IsModelLicensed(App.UserContext.IDN, Device.Model, Device.SerialNumber.Value, Device.NonMetrologicalFirmwareVersion.Value))
            {
                string message = string.Format(ResourcesHelper.FindResourceString("DeviceWithoutSoftwareLicenseMask"), DetectedSerialNumberForMessage);
                TULogger.WriteError("IDENTIFICATION ERROR: {0}", message);
                MessageBoxEx.ShowError(message, Title);
                return false;
            }

            return true;
        }

        public bool CheckIfSerialNumberExpected()
        {
            if (App.App2App.IsApplicable
                && !App.App2App.IsSerialNumberExpected(Device.SerialNumber.Value))
            {
                string message = string.Format(ResourcesHelper.FindResourceString("MessageWarningDetectedMismatchedDeviceSerialNumberMask"),
                                                DetectedSerialNumberForMessage, App.App2App.WorkOrder.SerialNumber.Value);
                return MessageBoxEx.ShowQuestion(message, Title) == MessageBoxResult.Yes;
            }

            return true;
        }

        public bool CheckIfActivitiesSupported()
        {
            if (App.App2App.IsApplicable
                && !App.App2App.AreActivitiesSupportedByModel(Device.Model))
            {
                string message = string.Format(ResourcesHelper.FindResourceString("MessageErrorUnsupportedActivitiesByDetectedDeviceMask"),
                                                ContractsResources.GetLocalizedDeviceModelName(Device.Model.Name));
                TULogger.WriteError("IDENTIFICATION ERROR: {0}", message);
                MessageBoxEx.ShowError(message, Title);
                return false;
            }

            return true;
        }

        public string Title { get; private set; }

        public DeviceCommContextHolder Holder { get; private set; }

        public BLWorkOrder WorkOrder { get; private set; }

        public IDevice Device { get { return WorkOrder.Device; } }

        public string DetectedSerialNumberForMessage { get { return !Device.SerialNumber.Value.IsNullOrEmpty() ? Device.SerialNumber.Value : "nd"; } }

        public List<IDeviceModel> KnownMatchingModels { get; private set; }

        public bool HasKnownMatchingModels { get { return KnownMatchingModels != null && KnownMatchingModels.Count() > 0; } }

        public IEnumerable<IDeviceModel> LicensedModels { get; private set; }

        public bool HasLicensedModels { get { return LicensedModels != null && LicensedModels.Count() > 0; } }
    }
}
