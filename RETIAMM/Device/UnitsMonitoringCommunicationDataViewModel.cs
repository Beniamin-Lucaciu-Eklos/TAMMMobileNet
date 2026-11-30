using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.Device
{
    public class UnitsMonitoringCommunicationDataViewModel : RETIAMMViewModelBase
    {
        public UnitsMonitoringCommunicationDataViewModel()
       : this(null, null)
        {
        }

        public UnitsMonitoringCommunicationDataViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            Bind();
            CreateCommands();
            EnsureMenuItems();
        }

        protected override void Initialize()
        {
            NumberOfActivations = new DeviceValueInfo<uint>(this, "NumberOfActivations", vi => new DeviceDefaultBehavior(vi));
            TotalTimeOfActivity = new DeviceValueInfo<uint>(this, "TotalTimeOfActivity", vi => new DeviceDefaultBehavior(vi));
            NumberOfNetworkRegistrations = new DeviceValueInfo<uint>(this, "NumberOfNetworkRegistrations", vi => new DeviceDefaultBehavior(vi));
            TotalTimeSpentInNetworkRegistration = new DeviceValueInfo<uint>(this, "TotalTimeSpentInNetworkRegistration", vi => new DeviceDefaultBehavior(vi));
            NumberOfSentBytes = new DeviceValueInfo<uint>(this, "NumberOfSentBytes", vi => new DeviceDefaultBehavior(vi));
            NumberOfReceivedBytes = new DeviceValueInfo<uint>(this, "NumberOfReceivedBytes", vi => new DeviceDefaultBehavior(vi));
            NumberOfReceivedFirmwarePacket = new DeviceValueInfo<uint>(this, "NumberOfReceivedFirmwarePacket", vi => new DeviceDefaultBehavior(vi));
            TotalTimeSpentInPaging = new DeviceValueInfo<uint>(this, "TotalTimeSpentInPaging", vi => new DeviceDefaultBehavior(vi));
            TotalTimeSpentInDeepSleep = new DeviceValueInfo<uint>(this, "TotalTimeSpentInDeepSleep", vi => new DeviceDefaultBehavior(vi));
            GsmStatusComTestDetailResult = new DeviceValueInfo<uint>(this, "GsmStatusComTestDetailResult", vi => new DeviceDefaultBehavior(vi));
        }

        public void Bind(ProceedEventArgs eExecutionResult)
        {
            IDevice device = eExecutionResult.Activity.Device;

            NumberOfActivations.GetValuesFrom(device.NumberOfActivations, true);
            NumberOfActivations.Behavior.Description = device.NumberOfActivations.IsValid ? device.NumberOfActivations.Value.ToString() : null;

            TotalTimeOfActivity.GetValuesFrom(device.TotalTimeOfActivity, true);
            TotalTimeOfActivity.Behavior.Description = device.TotalTimeOfActivity.IsValid ? device.TotalTimeOfActivity.Value.ToString() : null;

            NumberOfNetworkRegistrations.GetValuesFrom(device.NumberOfNetworkRegistrations, true);
            NumberOfNetworkRegistrations.Behavior.Description = device.NumberOfNetworkRegistrations.IsValid ? device.NumberOfNetworkRegistrations.Value.ToString() : null;

            TotalTimeSpentInNetworkRegistration.GetValuesFrom(device.TotalTimeSpentInNetworkRegistration, true);
            TotalTimeSpentInNetworkRegistration.Behavior.Description = device.TotalTimeSpentInNetworkRegistration.IsValid ? device.TotalTimeSpentInNetworkRegistration.Value.ToString() : null;

            NumberOfSentBytes.GetValuesFrom(device.NumberOfSentBytes, true);
            NumberOfSentBytes.Behavior.Description = device.NumberOfSentBytes.IsValid ? device.NumberOfSentBytes.Value.ToString() : null;

            NumberOfReceivedBytes.GetValuesFrom(device.NumberOfReceivedBytes, true);
            NumberOfReceivedBytes.Behavior.Description = device.NumberOfReceivedBytes.IsValid ? device.NumberOfReceivedBytes.Value.ToString() : null;

            NumberOfReceivedFirmwarePacket.GetValuesFrom(device.NumberOfReceivedFirmwarePacket, true);
            NumberOfReceivedFirmwarePacket.Behavior.Description = device.NumberOfReceivedFirmwarePacket.IsValid ? device.NumberOfReceivedFirmwarePacket.Value.ToString() : null;

            TotalTimeSpentInPaging.GetValuesFrom(device.TotalTimeSpentInPaging, true);
            TotalTimeSpentInPaging.Behavior.Description = device.TotalTimeSpentInPaging.IsValid ? device.TotalTimeSpentInPaging.Value.ToString() : null;

            TotalTimeSpentInDeepSleep.GetValuesFrom(device.TotalTimeSpentInDeepSleep, true);
            TotalTimeSpentInDeepSleep.Behavior.Description = device.TotalTimeSpentInDeepSleep.IsValid ? device.TotalTimeSpentInDeepSleep.Value.ToString() : null;

            GsmStatusComTestDetailResult.GetValuesFrom(device.GsmStatusComTestDetailResult, true);
            GsmStatusComTestDetailResult.Behavior.Description = device.GsmStatusComTestDetailResult.IsValid ? GetGsmStatusDescription(GsmStatusComTestDetailResult.Value) : null;
        }

        private string GetGsmStatusDescription(uint value)
        {
            string txt = "";
            string description = "";

            switch (value)
            {
                case 0x0:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x00");
                    break;
                case 0x10:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x10");
                    break;
                case 0x20:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x20");
                    break;
                case 0x30:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x30");
                    break;
                case 0x40:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x40");
                    break;
                case 0x50:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x50");
                    break;
                case 0x60:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x60");
                    break;
                case 0x70:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x70");
                    break;
                case 0x80:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x80");
                    break;
                case 0x90:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0x90");
                    break;
                case 0xA0:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0xA0");
                    break;
                case 0xC0:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0xC0");
                    break;
                case 0xD0:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0xD0");
                    break;
                case 0xD1:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0xD1");
                    break;
                case 0xD2:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0xD2");
                    break;
                case 0xD3:
                    description = Resources.ResourcesHelper.GetResourceString("GsmStatusComTestDetailResult_0xD3");
                    break;
                default:
                    description = "Nd";
                    break;
            }

            txt = "(" + value.ToString() + ") " + description;

            return txt;
        }

        public DeviceValueInfo<uint> NumberOfActivations { get; protected set; }

        public DeviceValueInfo<uint> TotalTimeOfActivity { get; protected set; }

        public DeviceValueInfo<uint> NumberOfNetworkRegistrations { get; protected set; }

        public DeviceValueInfo<uint> TotalTimeSpentInNetworkRegistration { get; protected set; }

        public DeviceValueInfo<uint> NumberOfSentBytes { get; protected set; }

        public DeviceValueInfo<uint> NumberOfReceivedBytes { get; protected set; }

        public DeviceValueInfo<uint> NumberOfReceivedFirmwarePacket { get; protected set; }

        public DeviceValueInfo<uint> TotalTimeSpentInPaging { get; protected set; }

        public DeviceValueInfo<uint> TotalTimeSpentInDeepSleep { get; protected set; }

        public DeviceValueInfo<uint> GsmStatusComTestDetailResult { get; protected set; }

        protected override void CreateCommands()
        {
            base.CreateCommands();
        }
    }
}
