using RETIAMM.BL.WorkOrder;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.Resources;
using System;

namespace RETIAMM.Device.Controls.WakeUp
{
    public class UnitsPushSchedulerStrategiesViewModel : RETIAMMViewModelBase
    {
        public UnitsPushSchedulerStrategiesViewModel()
       : this(null, null, null)
        {
        }

        public UnitsPushSchedulerStrategiesViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            Bind(workOrder);
            AcceptChanges();
        }

        protected override void Initialize()
        {
            PushScheduler1ExecutionTime = new PushSchedulerExecutionTimeViewModel(this,
                FormatValidationPropertyWithParentPropertyName("PushScheduler1ExecutionTime"), ResourcesHelper.FindResourceString("IsSchedule1Enabled"), WorkOrder);
            PushScheduler2ExecutionTime = new PushSchedulerExecutionTimeViewModel(this,
                FormatValidationPropertyWithParentPropertyName("PushScheduler2ExecutionTime"), ResourcesHelper.FindResourceString("IsSchedule2Enabled"), WorkOrder);
            PushScheduler3ExecutionTime = new PushSchedulerExecutionTimeViewModel(this,
                FormatValidationPropertyWithParentPropertyName("PushScheduler3ExecutionTime"), ResourcesHelper.FindResourceString("IsSchedule3Enabled"), WorkOrder);
            PushScheduler4ExecutionTime = new PushSchedulerExecutionTimeViewModel(this,
                FormatValidationPropertyWithParentPropertyName("PushScheduler4ExecutionTime"), ResourcesHelper.FindResourceString("IsSchedule4Enabled"), WorkOrder);

            RandomisationStartInterval = new RETIAMMValueInfo<TimeSpan?>(this, FormatValidationPropertyWithParentPropertyName("RandomisationStartInterval"));
        }

        public void SetupValidations(RETIAMMViewModelBase context,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler1Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler2Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler3Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler4Setting,
            IDeviceValue<TimeSpan?> randomAwakeningTime,
            Func<bool> isSupported)
        {
            PushScheduler1ExecutionTime.SetupValidations(context, pushScheduler1Setting, isSupported);
            PushScheduler2ExecutionTime.SetupValidations(context, pushScheduler2Setting, isSupported);
            PushScheduler3ExecutionTime.SetupValidations(context, pushScheduler3Setting, isSupported);
            PushScheduler4ExecutionTime.SetupValidations(context, pushScheduler4Setting, isSupported);
            this.AddValidationForRandomisationStartIntervalUnitsPushScheduler(context, RandomisationStartInterval, randomAwakeningTime, isSupported);
        }

        private void Bind(BLWorkOrder workOrder)
        {
            base.Bind();

            WorkOrder = workOrder;

            Validate();
        }

        public void Bind(IDeviceValue<PushSchedulerExecutionTime> pushScheduler1Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler2Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler3Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler4Setting,
            IDeviceValue<TimeSpan?> randomAwakeningTime)
        {
            PushScheduler1ExecutionTime.Bind(pushScheduler1Setting);
            PushScheduler2ExecutionTime.Bind(pushScheduler2Setting);
            PushScheduler3ExecutionTime.Bind(pushScheduler3Setting);
            PushScheduler4ExecutionTime.Bind(pushScheduler4Setting);

            RandomisationStartInterval.SetValue(randomAwakeningTime.Value);
        }

        public void OnSetupActivityForWriting(IDeviceValue<PushSchedulerExecutionTime> pushScheduler1Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler2Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler3Setting,
            IDeviceValue<PushSchedulerExecutionTime> pushScheduler4Setting,
            IDeviceValue<TimeSpan?> randomAwakeningTime)
        {
            pushScheduler1Setting.Value = null;
            pushScheduler2Setting.Value = null;
            pushScheduler3Setting.Value = null;
            pushScheduler4Setting.Value = null;
            randomAwakeningTime.Value = null;

            pushScheduler1Setting.Value = PushScheduler1ExecutionTime.GetValueIfEnabled();
            pushScheduler2Setting.Value = PushScheduler2ExecutionTime.GetValueIfEnabled();
            pushScheduler3Setting.Value = PushScheduler3ExecutionTime.GetValueIfEnabled();
            pushScheduler4Setting.Value = PushScheduler4ExecutionTime.GetValueIfEnabled();
            randomAwakeningTime.Value = RandomisationStartInterval.Value;
        }

        public BLWorkOrder WorkOrder { get; set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler1ExecutionTime { get; protected set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler2ExecutionTime { get; protected set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler3ExecutionTime { get; protected set; }

        public PushSchedulerExecutionTimeViewModel PushScheduler4ExecutionTime { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> RandomisationStartInterval { get; protected set; }
    }
}