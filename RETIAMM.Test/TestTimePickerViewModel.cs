using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.MVVM.Helpers;
using RETIAMM.Extensions;

namespace RETIAMM.Test
{
    public class TestTimePickerViewModel : RETIAMMViewModelBase
    {
        public TestTimePickerViewModel()
            : base(null, null)
        {
            Initialize();
            SetupValidations();
            Bind();
        }

        public RETIAMMValueInfo<TimeSpan?> AwakeningTime { get; protected set; }
        public RETIAMMValueInfo<TimeSpan?> PushTime { get; protected set; }

        protected override void Initialize()
        {
            AwakeningTime = new RETIAMMValueInfo<TimeSpan?>(this, "AwakeningTime");
            AwakeningTime.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);

            PushTime = new RETIAMMValueInfo<TimeSpan?>(this, "PushTime");
            PushTime.UpdateToolTipErrorPlacementMode(System.Windows.Controls.Primitives.PlacementMode.Right);
        }

        protected void SetupValidations()
        {
            this.AddValidationForFatal(() => this.AwakeningTime)
                      .When(() => AwakeningTime.Value == null);
            this.AddValidationForFatal(() => this.PushTime)
                     .When(() => PushTime.Value == TimeSpan.FromMinutes(1));
        }

        protected override void Bind()
        {
            AwakeningTime.SetValue(null);
            PushTime.SetValue(null);
        }

    }
}
