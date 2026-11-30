using DBEnum;
using RETIAMM.BL.Settings;
using RETIAMM.BL.WorkOrder;
using RETIAMM.Common;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Helpers;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Observable;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Devices.Enigma;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.CustomUI;
using RETIAMM.WorkOrder;
using RETIAMM.MVVM.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;

namespace RETIAMM.Device.ViewModels
{
    public abstract class DeviceMainBaseViewModel : DeviceActivityReadBaseViewModel
    {
        public DeviceValueInfo<string> Model { get; protected set; }

        public DeviceValueInfo<string> SerialNumber { get; protected set; }

        public DeviceValueInfo<string> Disco { get; protected set; }

        public DeviceValueInfo<DateTime?> LocalTime { get; protected set; }

        public DeviceValueInfo<string> TimeZone { get; protected set; }

        public DeviceMainBaseViewModel(WorkOrderPerformViewModel parent)
            : base(parent, null, validateAfterUILoaded: false)
        {
        }

        protected override void Initialize()
        {
            Model = new DeviceValueInfo<string>(this, "Model", vi => new DeviceDefaultBehavior(vi));

            SerialNumber = new DeviceValueInfo<string>(this, "SerialNumber", vi => new DeviceDefaultBehavior(vi));

            Disco = new DeviceValueInfo<string>(this, "Disco", vi => new DeviceDefaultBehavior(vi));

            LocalTime = new DeviceValueInfo<DateTime?>(this, "LocalTime", vi => new DeviceLocalTimeBehavior(vi));
            TimeZone = new DeviceValueInfo<string>(this, "TimeZone", vi => new DeviceDefaultBehavior(vi));

            HeaderTitle = ResourcesHelper.FindResourceString("Device");
            HeaderIcon = ResourcesHelper.ImageHeaderDeviceMain;
        }

        protected override void Bind()
        {
            base.Bind();
            Bind(WorkOrder, Activity);
        }

        public virtual void Bind(BLWorkOrder workOrder, IDeviceActivity activity)
        {
            HeaderSubTitle = string.Format("{0}", WorkOrder.Organizer.IDTLL);

            IDevice device = workOrder.Device;

            if (device.Model != null)
            {
                string modelName = ContractsResources.GetLocalizedDeviceModelName(device.Model.Name);
                Model.SetValue(modelName, device.SerialNumber.ValueException, true);
                Model.Behavior.Description = !device.Model.IsUndefined ? modelName : null;
            }
            else
            {
                Model.SetValue(null);
                Model.Behavior.Description = null;
            }

            SerialNumber.GetValuesFrom(device.SerialNumber);
            SerialNumber.IsExpected = !IsIntegrationMode || workOrder.Organizer.IDTLL == null || device.SerialNumber.Value == workOrder.Organizer.IDTLL;
            SerialNumber.Behavior.Description = device.SerialNumber.Value;

            Disco.GetValuesFrom(device.Disco);
            Disco.IsExpected = !IsIntegrationMode 
                                || workOrder.Organizer.Disco.Value.IsNullOrEmpty() 
                                || device.Disco.Value == workOrder.Organizer.Disco.Value;
            Disco.Behavior.Description = device.Disco.Value;

            LocalTime.SetValue(device.LocalTime.IsValid ? device.LocalTime.Value : (DateTime?)null, device.LocalTime.ValueException, device.LocalTime.IsExpected);
            LocalTime.IsExpected = (DateTime.Now - device.LocalTime.Value).TotalMinutes < RETIAMMSettings.MaxDeviceDateTimeDeviationMinutes;

            KvpStringObservableCollection timeZones = ObservableCollectionsHelper.UITimezones();
            string timeZoneDBValue = device.TimeZone.Value != null ? DBEnum<KnownTimeZoneValues>.GetDBValue(device.TimeZone.Value.Value) : string.Empty;
            KVStringPair kvpTimeZone = timeZones.FirstOrDefault(x => x.Key == timeZoneDBValue);
            TimeZone.SetValue(device.TimeZone.IsValid && kvpTimeZone != null ? kvpTimeZone.Key : null, device.TimeZone.ValueException);
            TimeZone.IsExpected = !IsIntegrationMode || activity == null || activity.DB.TimeZone.Value == null || device.TimeZone.Value == activity.DB.TimeZone.Value;
            TimeZone.Behavior.Description = kvpTimeZone != null ? kvpTimeZone.Value : null;

            Validate();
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
    }
}
