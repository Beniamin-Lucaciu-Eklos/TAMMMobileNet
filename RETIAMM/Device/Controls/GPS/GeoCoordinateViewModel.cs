using RETIAMM.Contracts.IValue;
using RETIAMM.MVVM.ModernUI.Behaviors;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Events;
using RETIAMM.Common;
using RETIAMM.CustomUI;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Device.Controls.GPS
{
    public class GeoCoordinateViewModel : RETIAMMViewModelBase
    {
        public static IntRangeValidator LatitudeRangeValidator = new IntRangeValidator() { MinValue = -90, MaxValue = 90, MaxChars = 3, AllowedPositiveNegativeSign = true };
        public static IntRangeValidator LongitudeRangeValidator = new IntRangeValidator() { MinValue = -180, MaxValue = 180, MaxChars = 4, AllowedPositiveNegativeSign = true };

        private readonly IValueInfo<bool> _geoPositionChanged;

        public GeoCoordinateViewModel()
            : this(null, null, null, null)
        {
        }

        public GeoCoordinateViewModel(GeoPositionViewModel parent, string propertyName, IntRangeValidator degreesValidator, IValueInfo<bool> geoPositionChanged)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            DegreesValidator = degreesValidator;
            _geoPositionChanged = geoPositionChanged;

            Initialize();
            Bind();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            Degrees = new RETIAMMValueInfo<string>(this, "Degrees");
            Degrees.ValueChanged += (new EventHandler<EventArgs>(GeoCoordinatesValues_Changed)).MakeWeak(eh => Degrees.ValueChanged -= eh);
            Minutes = new RETIAMMValueInfo<string>(this, "Minutes");
            Minutes.ValueChanged += (new EventHandler<EventArgs>(GeoCoordinatesValues_Changed)).MakeWeak(eh => Minutes.ValueChanged -= eh);
            Seconds = new RETIAMMValueInfo<string>(this, "Seconds");
            Seconds.ValueChanged += (new EventHandler<EventArgs>(GeoCoordinatesValues_Changed)).MakeWeak(eh => Seconds.ValueChanged -= eh);
        }

        private void GeoCoordinatesValues_Changed(object sender, EventArgs e)
        {
            if (!MaskedChanges)
            {
                try
                {
                    using (MaskChanges())
                        _geoPositionChanged.SetValue(!_geoPositionChanged.Value);
                }
                catch (Exception ex)
                {
                    TULogger.WriteError(ex);
                    MessageBoxEx.ShowError(ex);
                }
            }
        }

        public void Bind(GeoCoordinate value)
        {
            Degrees.SetValue(value.Degrees.FormatAsUINumeric());
            Minutes.SetValue(value.Minutes.FormatAsUINumeric());
            Seconds.SetValue(value.Seconds.FormatAsUINumeric());
        }

        public IntRangeValidator DegreesValidator { get; protected set; }

        public RETIAMMValueInfo<string> Degrees { get; protected set; }

        public RETIAMMValueInfo<string> Minutes { get; protected set; }

        public RETIAMMValueInfo<string> Seconds { get; protected set; }

        public GeoCoordinate GetValue()
        {
            double degrees = Degrees.Value.TryParseAsDouble() ?? 0;
            double minutes = Minutes.Value.TryParseAsDouble() ?? 0;
            double seconds = Seconds.Value.TryParseAsDouble() ?? 0;

            GeoCoordinate geoCoordinate = new GeoCoordinate(degrees, minutes, seconds);
            return geoCoordinate;
        }

        public bool IsIncompleteContent()
        {
            return Degrees.Value.IsNullOrWhiteSpace()
                || Minutes.Value.IsNullOrWhiteSpace()
                || Seconds.Value.IsNullOrWhiteSpace();
        }
    }
}