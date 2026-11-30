using RETIAMM.Contracts.Devices;
using RETIAMM.Device.ViewModels;
using RETIAMM.Extensions;
using RETIAMM.Common.Extensions;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace RETIAMM.Device.Controls.GPS
{
    public class GeoPositionViewModel : RETIAMMViewModelBase
    {
        private IDeviceValue<GeoPosition> _originalValue;

        public GeoPositionViewModel(DeviceActivityWriteBaseViewModel parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Parent = parent;
            Initialize();
            Bind();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            GeoPositionChanged = new RETIAMMValueInfo<bool>(this, FormatValidationPropertyWithParentPropertyName("GeoCoordinatesChange"));

            Latitude = new GeoCoordinateViewModel(this, "Latitude", GeoCoordinateViewModel.LatitudeRangeValidator, GeoPositionChanged);
            Longitude = new GeoCoordinateViewModel(this, "Longitude", GeoCoordinateViewModel.LongitudeRangeValidator, GeoPositionChanged);
        }

        public void SetupValidations(RETIAMMViewModelBase context)
        {
            GeoPositionChanged.SetValidationContext(context);

            context.AddValidationForMismatch(() => GeoPositionChanged)
               .When(() =>
               {
                   bool isMismatch = false;
                   if (_originalValue.With(x => x.IsValid))
                   {
                       isMismatch = Latitude.GetValue() != _originalValue.Value.Latitude
                                    || Longitude.GetValue() != _originalValue.Value.Longitude;
                   }

                   return isMismatch;
               })
               .ExceptWhenNot(() => UIDeviceRules.IsDroneKompactSupported(Parent.Device.Model));
        }

        public void Bind(Func<IDeviceModel> getDeviceModel, IDeviceValue<GeoPosition> value)
        {
            base.Bind();

            _originalValue = value;

            Latitude.Bind(_originalValue.Value.Latitude);
            Longitude.Bind(_originalValue.Value.Longitude);

            Validate();
        }

        public new DeviceActivityWriteBaseViewModel Parent { get; protected set; }

        public GeoCoordinateViewModel Latitude { get; protected set; }

        public GeoCoordinateViewModel Longitude { get; protected set; }

        public RETIAMMValueInfo<bool> GeoPositionChanged { get; protected set; }
    }
}
