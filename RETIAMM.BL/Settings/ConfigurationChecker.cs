using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using BLResources = RETIAMM.Resources.BL.Resources;
using RETIAMM.Comm.Helpers;
using RETIAMM.Common;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Services;
using RETIAMM.Common.Security;
using RETIAMM.BL.Services;
using RETIAMM.Common.Events;

namespace RETIAMM.BL.Settings
{
    [Flags]
    public enum ConfigurationCheckMode : ushort
    {
        WebServiceAddress = 0x1,
        InitialConfiguration = 0x2,
        ScheduledSynchronization = 0x4,
        TSMActivationValidity = 0x8,
        TSMOnlineActivationValidity = 0x10
    }

    public enum ConfigurationCheckStatus
    {
        MissingWebService,
        MissingConfiguration,
        ConfigurationDone,
    }

    public class ConfigurationCheckResult
    {
        public ConfigurationCheckResult(ConfigurationCheckStatus status)
        {
            this.Status = status;
        }

        public ConfigurationCheckStatus Status { get; set; }
        public string ErrorMessage { get; set; }
    }


    public class ConfigurationChecker
    {
        public ConfigurationCheckResult DoIt(ConfigurationCheckMode mode)
        {
            ConfigurationCheckResult result = new ConfigurationCheckResult(ConfigurationCheckStatus.ConfigurationDone);

            try
            {
                HashSet<string> messages = new HashSet<string>();
                Action<ConfigurationCheckStatus> setResultIfNeeded = newStatus =>
                                    result.Status = result.Status == ConfigurationCheckStatus.ConfigurationDone
                                                    ? newStatus
                                                    : result.Status;

                if (mode.HasFlag(ConfigurationCheckMode.WebServiceAddress) && !CheckWebServiceAddress(messages))
                {
                    result.Status = ConfigurationCheckStatus.MissingWebService;
                }

                if (mode.HasFlag(ConfigurationCheckMode.InitialConfiguration))
                {
                    if (!CheckOpticalProbePortAddress(messages))
                        setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);

                    if (!CheckInitialConfiguration(messages))
                        setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);
                }

                if (mode.HasFlag(ConfigurationCheckMode.ScheduledSynchronization) && !CheckScheduledSynchronization(messages))
                {
                    setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);
                }

                if (mode.HasFlag(ConfigurationCheckMode.TSMActivationValidity) && !CheckTSMActivationValidity(messages))
                {
                    setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);
                }

                if (result.Status != ConfigurationCheckStatus.MissingWebService)
                {
                    if (mode.HasFlag(ConfigurationCheckMode.TSMOnlineActivationValidity) && !CheckTSMOnlineActivationValidity(messages))
                    {
                        setResultIfNeeded(ConfigurationCheckStatus.MissingConfiguration);
                    }
                }

                result.ErrorMessage = BuildFullErrorMessage(messages);
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                result.Status = ConfigurationCheckStatus.MissingConfiguration;
                result.ErrorMessage = ex.Message;
                //intentionally not rethrown
            }

            return result;
        }

        public static bool CheckWebServiceAddress(string uriString)
        {
            bool isValid = true;

            try
            {
                Uri uriWS = new Uri(uriString);
            }
            catch
            {
                isValid = false;
            }

            return isValid;
        }

        private bool CheckWebServiceAddress(HashSet<string> messages)
        {
            bool isValid = CheckWebServiceAddress(RETIAMMSettings.Instance.RETIAMMServiceAddress);

            if (!isValid)
                messages.Add(BLResources.MessageAMMServiceAddressMandatory);

            return isValid;
        }

        private bool CheckOpticalProbePortAddress(HashSet<string> messages)
        {
            bool isValid = true;

            if (RETIAMMSettings.Instance.OpticalProbePort.IsNullOrWhiteSpace())
            {
                isValid = false;
                messages.Add(BLResources.MessageIOPortMandatory);
            }

            return isValid;
        }

        private bool CheckInitialConfiguration(HashSet<string> messages)
        {
            bool isValid = true;

            if (RETIAMMSettings.Instance.IsInitialSynchronizationNeeded)
            {
                isValid = false;
                messages.Add(BLResources.MessageSynchronizationMandatory);
            }

            if (!TSMActivationHelper.IsTSMActivated())
            {
                isValid = false;
                messages.Add(BLResources.MessageSynchronizationMandatory);
            }

            return isValid;
        }

        private bool CheckScheduledSynchronization(HashSet<string> messages)
        {
            bool isValid = true;

            if (RETIAMMSettings.Instance.IsScheduledSynchExpired)
            {
                isValid = false;
                messages.Add(BLResources.MessageSynchronizationMandatory);
            }

            return isValid;
        }

        private bool CheckTSMActivationValidity(HashSet<string> messages)
        {
            return TSMActivationHelper.IsTSMActivated();
        }

        private bool CheckTSMOnlineActivationValidity(HashSet<string> messages)
        {
            bool isValid = true;

            if (TSMActivationHelper.IsTSMActivated())
            {
                WebServiceOutcome<bool?> outcome;

                using (IAMMServiceProxy svcAMM = CreateLightWeightService())
                    outcome = svcAMM.CheckTSMLibraryActivation();

                if (outcome.Outcome == DataOutcomes.Success)
                {
                    if (!(outcome.Result ?? false))
                    {
                        try
                        {
                            TSMActivationHelper.DeleteActivation();
                        }
                        catch (Exception ex)
                        {
                            TULogger.WriteError(ex);
                            //intentionally not rethrown
                        }
                        isValid = false;
                        messages.Add(BLResources.MessageSynchronizationMandatory);
                    }
                }
            }
            else
            {
                isValid = false;
                messages.Add(BLResources.MessageSynchronizationMandatory);
            }

            return isValid;
        }

        private IAMMServiceProxy CreateLightWeightService()
        {
            IAMMServiceProxy svcAMM = new AMMServiceProxy(new UserContext(),
                                                            RETIAMMSettings.Instance.RETIAMMServiceAddress,
                                                            Mediator.Instance);
            return svcAMM;
        }

        private string BuildFullErrorMessage(HashSet<string> messages)
        {
            StringBuilder sbErrorMessages = new StringBuilder();

            if (messages.Count > 0)
            {
                string header = string.Format("{0}{1}", BLResources.MessageConfigurationFieldsMandatory, messages.Count > 1 ? ":" : string.Empty);
                sbErrorMessages.AppendLine(header);

                Func<string, string> getLine = new Func<string, string>(msg => messages.Count > 1 ? "- " + msg : msg);
                foreach (string message in messages)
                {
                    sbErrorMessages.AppendLine(getLine(message));
                }
            }

            return sbErrorMessages.ToString();
        }
    }
}