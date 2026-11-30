using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using RETIAMM.BL.Settings;
using RETIAMM.Contracts.Apm;
using RETIAMM.BL.Helpers;
using RETIAMM.Common.Apm;
using RETIAMM.Comm.Helpers;
using RETIAMM.Contracts.MDMServiceAMMReference;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.Services;
using CommResources = RETIAMM.Resources.Comm.Resources;
using BLResources = RETIAMM.Resources.BL.Resources;

namespace RETIAMM.BL.Synchronization
{
    public class SynchronizeWithRETIAMMServerTask : TaskBase<WebServiceOutcome>
    {
        private IAMMServiceProxy _svcAMM;
        private RETIAMMSettings _settings;

        public SynchronizeWithRETIAMMServerTask(IAMMServiceProxy svcAMM, RETIAMMSettings settings)
        {
            _svcAMM = svcAMM;
            _settings = settings;
        }

        protected override void OnStartTask(IAsyncResult<WebServiceOutcome> asyncResult)
        {
            try
            {
                if (!CanPerform(CommResources.StartCommunication, 0))
                    throw new TaskCanceledException();

                TransactionHelper.Transactional(inTransaction =>
                {
                    WebServiceOutcome outcome = new WebServiceOutcome(DataOutcomes.OtherErrors);
                    while (true)
                    {
                        if (!TSMActivationHelper.IsTSMActivated())
                        {
                            if (!CanPerform(BLResources.ActivationTSMLibrary, 15))
                                throw new TaskCanceledException();

                            var outcomeActivationKey = _svcAMM.GetTSMLibraryActivationKey();
                            outcome.GetValuesFrom(outcomeActivationKey);
                            if (outcomeActivationKey.Outcome != DataOutcomes.Success)
                                break;

                            TSMActivationHelper.Activate(outcomeActivationKey.Result.ToHexString());

                            if (!TSMActivationHelper.IsTSMActivated())
                                throw new InvalidOperationException(BLResources.UnableToActivateTSMLibrary);
                        }

                        if (!CanPerform(BLResources.SynchronizationWorkOrder, 30))
                            throw new TaskCanceledException();

                        var outcomeAzi = SynchronizationHelper.DownloadAndSaveAziItems(_svcAMM);
                        outcome.GetValuesFrom(outcomeAzi);
                        if (outcomeAzi.Outcome != DataOutcomes.Success)
                            break;

                        if (!CanPerform(BLResources.SynchronizationOperatori, 45))
                            throw new TaskCanceledException();

                        var outcomeOpe = SynchronizationHelper.DownloadAndSaveOpeItems(_svcAMM);
                        outcome.GetValuesFrom(outcomeOpe);
                        if (outcomeOpe.Outcome != DataOutcomes.Success)
                            break;

                        if (!CanPerform(BLResources.SynchronizationConfigurazione, 60))
                            throw new TaskCanceledException();

                        var outcomeConfig = SynchronizationHelper.DownloadAndSaveConfigurationItems(_svcAMM);
                        outcome.GetValuesFrom(outcomeConfig);
                        if (outcomeConfig.Outcome != DataOutcomes.Success)
                            break;

                        if (!_svcAMM.UserContext.IsEmpty)
                        {
                            if (!CanPerform(BLResources.SynchronizationFirmwareVersions, 75))
                                throw new TaskCanceledException();

                            var outcomefirmwares = SynchronizationHelper.DownloadAndSaveFirmwareVersionsItems(_svcAMM);
                            outcome.GetValuesFrom(outcomefirmwares);
                            if (outcomefirmwares.Outcome != DataOutcomes.Success)
                                break;

                            bool isDroneKompactEnabled = CFGNEGDB.IsDroneKompactModuleEnabled(_svcAMM.UserContext.IDN);
                            if (isDroneKompactEnabled)
                            {
                                if (!CanPerform(BLResources.SynchronizingATC, 85))
                                    throw new TaskCanceledException();

                                var outcomeAtc = SynchronizationHelper.DownloadAndSaveATC(_svcAMM);
                                outcome.GetValuesFrom(outcomeAtc);
                                if (outcomeAtc.Outcome != DataOutcomes.Success)
                                    break;

                                if (!CanPerform(BLResources.SynchronizingSHUCAR, 95))
                                    throw new TaskCanceledException();

                                var outcomeSHUCAR = SynchronizationHelper.DownloadAndSaveSHUCAR(_svcAMM);
                                outcome.GetValuesFrom(outcomeSHUCAR);
                                if (outcomeSHUCAR.Outcome != DataOutcomes.Success)
                                    break;
                            }
                        }

                        break;
                    }

                    switch (outcome.Outcome)
                    {
                        case DataOutcomes.Success:
                            _settings.SaveLastUpdateInfoAziendaDateTime(DateTime.Now);
                            asyncResult.SetAsCompleted(outcome, false);
                            break;

                        default:
                            if (_svcAMM.Status == WebServiceStatus.Online)
                                throw new InvalidOperationException(Resources.BL.Resources.ServiceRefusedRequest);
                            else
                                throw new InvalidOperationException(Resources.BL.Resources.UnableAccessService);
                    }
                });
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                asyncResult.SetAsCompleted(ex, false);
            }
        }

        protected override WebServiceOutcome DefaultResult { get { return new WebServiceOutcome(DataOutcomes.OtherErrors); } }
    }
}
