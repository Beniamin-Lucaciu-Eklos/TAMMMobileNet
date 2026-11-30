using System;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Commands;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Observable;
using RETIAMM.CustomUI;
using RETIAMM.MVVM.Menu;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.IValue;
using System.Linq;
using RETIAMM.MVVM.Views;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.WorkOrder;

namespace RETIAMM.Device.ViewModels.Datalogger.AdvancedSettings
{
    public class AdvancedSettingsForDataloggerViewModel : DeviceActivityWriteBaseViewModel
    {
        public AdvancedSettingsForDataloggerViewModel(WorkOrderPerformViewModel parent)
            : base(parent, DeviceActivityCauses.AdvancedSettings, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            base.Initialize();

            GeneralSection = new AdvancedSettingsGeneralForDataloggerViewModel(Parent, DeviceActivityCauses.AdvancedSettings);
            DigitalIOSection = new AdvancedSettingsDigitalIOForDataloggerViewModel(Parent, DeviceActivityCauses.AdvancedSettings);
            AnalysisDataSection = new AdvancedSettingsAnalysisDataForDataloggerViewModel(Parent, DeviceActivityCauses.AdvancedSettings);
            CalibrationSection = new AdvancedSettingsCalibrationForDataloggerViewModel(Parent, DeviceActivityCauses.AdvancedSettings);

            HeaderTitle = ResourcesHelper.FindResourceString("AdvancedConfiguration");
            HeaderIcon = ResourcesHelper.ImageHeaderConfiguration;
        }

        protected override void SetupValidations()
        {
            base.SetupValidations();
        }

        protected override void Bind(Organizer organizer, IOrganizerRows activityDB)
        {
            base.Bind(organizer, activityDB);

            HeaderSubTitle = string.Format("{0}", organizer.IDTLL);

            IDevice device = WorkOrder.Device;
            IDeviceModel model = device.Model;

            Validate();
        }

        protected override void ManageRefreshNeed()
        {
            IDeviceSequence sequenceForReading = WorkOrder.Activities.FirstOrDefault(x => x.CAU == DeviceActivityCauses.ReadDiagnostics)
                                    .With(x => x.Sequences.FirstOrDefault(y => y.ID == SequenceModelParamForReading()));

            MustRefreshContent = sequenceForReading == null || !sequenceForReading.AreAllOperationExecuted;

            if (MustRefreshContent)
                Parent.ShowActivityWarning(ResourcesHelper.FindResourceString("ActivityWarningMustRefreshDevice"));
            else
                Parent.HideActivityWarning();
        }

        protected override void OnDeviceContentChanged()
        {
            try
            {
                Bind();
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        private bool _isActiveSectionChanging;
        private object ActiveSectionChanged(AdvancedSettingsSectionBaseForDataloggerViewModel dataContext)
        {
            if (_isActiveSectionChanging)
                return null;
            try
            {
                if (!CalibrationSection.IsActive.Value && !CalibrationSection.Cancel())
                {
                    _isActiveSectionChanging = true;
                    CalibrationSection.IsActive.SetValue(true);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
            finally
            {
                _isActiveSectionChanging = false;
            }

            return null;
        }

        private AdvancedSettingsSectionBaseForDataloggerViewModel GetActiveSection()
        {
            if (GeneralSection.IsActive.Value)
                return GeneralSection;
            else if (DigitalIOSection.IsActive.Value)
                return DigitalIOSection;
            else if (AnalysisDataSection.IsActive.Value)
                return AnalysisDataSection;
            else if (CalibrationSection.IsActive.Value)
                return CalibrationSection;
            else
                return null;
        }

        public override SequenceModelParam SequenceModelParamForReading()
        {
            return SequenceModelParam.SEQUENCE_READ_DIAGNOSTICS_ADVANCED_MINIDL;
        }

        public override IDeviceSequence PrepareActivitySequenceForWriting()
        {
            IDeviceSequence sequence = Activity.CreateSequenceIfNeededAndMakeCurrent(SequenceModelParam.SEQUENCE_DEFAULT);
            Activity.ClearSequence(sequence.ID, true);
            return sequence;
        }

        public override void OnSetupActivityForWriting()
        {
            base.OnSetupActivityForWriting();
        }

        public override ProceedResult Proceed(IDeviceActivityPerformer manager)
        {
            try
            {
                var activeSection = GetActiveSection();
                if (activeSection != null)
                {
                    if (CalibrationSection.Cancel())
                        return base.Proceed(activeSection);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }

            return new ProceedResult();
        }

        protected override bool CanProceed()
        {
            try
            {
                return !MustRefreshContent && GetActiveSection().SectionHeader != CalibrationSection.SectionHeader;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                //intentionally not notify to user
            }

            return false;
        }

        public override void OnViewCloseRequest(CloseViewRequestEventArgs e)
        {
            try
            {
                e.Cancel = !CalibrationSection.Cancel();
                if (!e.Cancel)
                {
                    GeneralSection.Dispose();
                    DigitalIOSection.Dispose();
                    AnalysisDataSection.Dispose();
                    CalibrationSection.Dispose();

                    base.OnViewCloseRequest(e);
                }
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                MessageBoxEx.ShowError(ex);
            }
        }

        public AdvancedSettingsGeneralForDataloggerViewModel GeneralSection { get; protected set; }

        public AdvancedSettingsDigitalIOForDataloggerViewModel DigitalIOSection { get; protected set; }

        public AdvancedSettingsAnalysisDataForDataloggerViewModel AnalysisDataSection { get; protected set; }

        public AdvancedSettingsCalibrationForDataloggerViewModel CalibrationSection { get; protected set; }

        public RelayCommand ActiveSectionChangedCommand { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();

            ActiveSectionChangedCommand = new RelayCommand(param => ActiveSectionChanged(param as AdvancedSettingsSectionBaseForDataloggerViewModel));
        }
    }
}