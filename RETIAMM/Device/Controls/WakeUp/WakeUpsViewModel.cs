using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common.Events;
using RETIAMM.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common;
using RETIAMM.CustomUI;

namespace RETIAMM.Device.Controls.WakeUp
{
    public class WakeUpsViewModel : RETIAMMViewModelBase
    {
        public WakeUpsViewModel()
            : this(null, null, null)
        {
        }

        public WakeUpsViewModel(RETIAMMViewModelBase parent, string propertyName, BLWorkOrder workOrder)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            Bind(workOrder);
            AcceptChanges();
        }

        protected override void Initialize()
        {
            AwakeningTime1 = new RETIAMMValueInfo<TimeSpan?>(this, "AwakeningTime1");
            AwakeningTime1.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
            AwakeningTime1.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => AwakeningTime1.ValueChanged -= eh);
            AwakeningTime2 = new RETIAMMValueInfo<TimeSpan?>(this, "AwakeningTime2");
            AwakeningTime2.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => AwakeningTime2.ValueChanged -= eh);
            AwakeningTime3 = new RETIAMMValueInfo<TimeSpan?>(this, "AwakeningTime3");
            AwakeningTime3.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => AwakeningTime3.ValueChanged -= eh);
            AwakeningTime4 = new RETIAMMValueInfo<TimeSpan?>(this, "AwakeningTime4");
            AwakeningTime4.ValueChanged += (new EventHandler<EventArgs>(AwakeningTime_ValueChanged)).MakeWeak(eh => AwakeningTime4.ValueChanged -= eh);
            AwakeningTimes = new List<RETIAMMValueInfo<TimeSpan?>>(new RETIAMMValueInfo<TimeSpan?>[] { AwakeningTime1, AwakeningTime2, AwakeningTime3, AwakeningTime4 });
            AwakeningTimeChange = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("AwakeningTimeChange"));
            AwakeningTimeChange.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            this.AddValidationForWakeUps(context, () => WorkOrder);
        }

        private void Bind(BLWorkOrder workOrder)
        {
            base.Bind();

            WorkOrder = workOrder;

            Validate();
        }

        private void AwakeningTime_ValueChanged(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                try
                {
                    using (MaskChanges())
                        AwakeningTimeChange.SetValue(!AwakeningTimeChange.Value);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }     

        public void OnSetupActivityForWriting(IDeviceValues valuesForWriting)
        {
            ReorderAwakeningTimes(AwakeningTimes);

            valuesForWriting.AwakeningTime1.SetValue(null);
            valuesForWriting.AwakeningTime2.SetValue(null);
            valuesForWriting.AwakeningTime3.SetValue(null);
            valuesForWriting.AwakeningTime4.SetValue(null);


            if (UIDeviceRules.IsWakeUp1Supported(WorkOrder.Device.Model))
                valuesForWriting.AwakeningTime1.Value = AwakeningTime1.Value;

            if (UIDeviceRules.IsWakeUp2Supported(WorkOrder.Device.Model))
                valuesForWriting.AwakeningTime2.Value = AwakeningTime2.Value;

            if (UIDeviceRules.IsWakeUp3Supported(WorkOrder.Device.Model))
                valuesForWriting.AwakeningTime3.Value = AwakeningTime3.Value;

            if (UIDeviceRules.IsWakeUp4Supported(WorkOrder.Device.Model))
                valuesForWriting.AwakeningTime4.Value = AwakeningTime4.Value;
        }

        private void ReorderAwakeningTimes(List<RETIAMMValueInfo<TimeSpan?>> awakeningTimes)
        {
            List<RETIAMMValueInfo<TimeSpan?>> reorderedTimes = new List<RETIAMMValueInfo<TimeSpan?>>();

            foreach (var time in awakeningTimes)
            {
                if (time.Value != null)
                    reorderedTimes.Add(time);
            }

            for (int i = 0; i < reorderedTimes.Count; i++)
            {
                awakeningTimes[i].SetValue(reorderedTimes[i].Value);
            }

            for (int i = reorderedTimes.Count; i < awakeningTimes.Count; i++)
            {
                awakeningTimes[i].SetValue(null);
            }
        }

        public BLWorkOrder WorkOrder { get; set; }

        public RETIAMMValueInfo<TimeSpan?> AwakeningTime1 { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> AwakeningTime2 { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> AwakeningTime3 { get; protected set; }

        public RETIAMMValueInfo<TimeSpan?> AwakeningTime4 { get; protected set; }

        public List<RETIAMMValueInfo<TimeSpan?>> AwakeningTimes { get; set; }

        public RETIAMMValueInfo<bool> AwakeningTimeChange { get; protected set; }
    }
}