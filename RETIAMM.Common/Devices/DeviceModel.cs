using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.IValue;
using RETIAMM.Contracts.WorkOrder;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;

namespace RETIAMM.Common.Devices
{
    public class DeviceModel : IDeviceModel
    {
        public const int DefaultCommunicationTestAfterWritingDelaySeconds = 60;
        public const StopBits DefaultStopBits = StopBits.One;
        public const Handshake DefaultHandshake = Handshake.None;
        protected const ushort DefaultFrameCounterShift = 0;
        protected const int DefaultWakeUpDurationMinutes = 30;

        protected List<ModelParam> _supportedParams;
        protected List<UIModelParamInfo> _supportedUIParams;
        protected List<SequenceModelParam> _supportedSequenceParams;
        protected List<DeviceActivityCauses> _supportedActivityCauses;
        protected List<Calibro> _calibri;
        protected List<CcaCiaAssociations> _ccaCiaAssociations;

        public DeviceModel(Manufacturer manufacturerDescription, DeviceModelNames name, PROTValues protocol, ProtocolVersions protocolVersion, ModelType modelType, CommunicationProfile commProfile,
                            IEnumerable<ModelParam> supportedParams,
                            IEnumerable<UIModelParamInfo> supportedUIParams,
                            IEnumerable<SequenceModelParam> supportedSequenceParams,
                            IEnumerable<DeviceActivityCauses> supportedActivityCauses,
                            IEnumerable<Calibro> calibri,
                            params string[] manufacturers)
            : this(manufacturerDescription, name, protocol, protocolVersion, modelType, commProfile, supportedParams, supportedUIParams, supportedSequenceParams, supportedActivityCauses, calibri, null, manufacturers)
        {
        }

        public DeviceModel(DeviceService service, Manufacturer manufacturerDescription, DeviceModelNames name, PROTValues protocol, ProtocolVersions protocolVersion, ModelType modelType, CommunicationProfile commProfile,
                            IEnumerable<ModelParam> supportedParams,
                            IEnumerable<UIModelParamInfo> supportedUIParams,
                            IEnumerable<SequenceModelParam> supportedSequenceParams,
                            IEnumerable<DeviceActivityCauses> supportedActivityCauses,
                            IEnumerable<Calibro> calibri,
                            params string[] manufacturers)
            : this(service, manufacturerDescription, name, DeviceModelVersions.UNDEFINED, protocol, protocolVersion, modelType, commProfile, supportedParams, supportedUIParams, supportedSequenceParams, supportedActivityCauses, calibri, null, manufacturers)
        {
        }

        public DeviceModel(Manufacturer manufacturerDescription, DeviceModelNames name, PROTValues protocol, ProtocolVersions protocolVersion, ModelType modelType, CommunicationProfile commProfile,
                            IEnumerable<ModelParam> supportedParams,
                            IEnumerable<UIModelParamInfo> supportedUIParams,
                            IEnumerable<SequenceModelParam> supportedSequenceParams,
                            IEnumerable<DeviceActivityCauses> supportedActivityCauses,
                            IEnumerable<Calibro> calibri,
                            IEnumerable<CcaCiaAssociations> ccaCiaAssociations,
                            params string[] manufacturers)
             : this(DeviceService.Gas, manufacturerDescription, name, DeviceModelVersions.UNDEFINED, protocol, protocolVersion, modelType, commProfile, supportedParams, supportedUIParams, supportedSequenceParams, supportedActivityCauses, calibri, ccaCiaAssociations, manufacturers)
        {

        }

        public DeviceModel(DeviceService service, Manufacturer manufacturerDescription, DeviceModelNames name, DeviceModelVersions modelVersion, PROTValues protocol, ProtocolVersions protocolVersion, ModelType modelType, CommunicationProfile commProfile,
                            IEnumerable<ModelParam> supportedParams,
                            IEnumerable<UIModelParamInfo> supportedUIParams,
                            IEnumerable<SequenceModelParam> supportedSequenceParams,
                            IEnumerable<DeviceActivityCauses> supportedActivityCauses,
                            IEnumerable<Calibro> calibri,
                            IEnumerable<CcaCiaAssociations> ccaCiaAssociations,
                            params string[] manufacturers)
        {
            DeviceModules = new List<string>();
            Manufacturers = new List<string>();
            CommProfile = new ValueInfo<CommunicationProfile>(null, "CommProfile");

            Clear();

            Service = service;
            Name = name;
            Protocol = protocol;
            ProtocolVersion = protocolVersion;
            ModelType = modelType;
            ModelVersion = modelVersion;

            CommProfile.SetValue(commProfile);
            _supportedParams = supportedParams != null ? new List<ModelParam>(supportedParams) : new List<ModelParam>();
            _supportedUIParams = supportedUIParams != null ? new List<UIModelParamInfo>(supportedUIParams) : new List<UIModelParamInfo>();
            _supportedSequenceParams = supportedSequenceParams != null ? new List<SequenceModelParam>(supportedSequenceParams) : new List<SequenceModelParam>();
            _supportedActivityCauses = supportedActivityCauses != null ? new List<DeviceActivityCauses>(supportedActivityCauses) : new List<DeviceActivityCauses>();
            _ccaCiaAssociations = ccaCiaAssociations != null ? new List<CcaCiaAssociations>(ccaCiaAssociations) : new List<CcaCiaAssociations>();

            _calibri = calibri != null && calibri.Count() > 0 ? new List<Calibro>(calibri) : new List<Calibro>(new Calibro[] { Calibro.Undefined });

            if (manufacturers != null)
                Manufacturers.AddRange(manufacturers);

            ManufacturerDescription = manufacturerDescription;
        }

        public void Clear()
        {
            Service = DeviceService.Undefined;
            Name = DeviceModelNames.UNDEFINED;
            ModelVersion = DeviceModelVersions.UNDEFINED;
            Protocol = PROTValues.UNDEFINED;
            ProtocolVersion = ProtocolVersions.UNDEFINED;
            ModelType = ModelType.Unknown;
            CommProfile.Value = CommunicationProfile.Undefined;
            BaudRates = null;
            StopBits = DefaultStopBits;
            Handshake = DefaultHandshake;
            KeepConnectionOpened = false;
            KeepPhysicalLayerOpened = false;
            SkipReleaseAssociation = false;
            KeepZveiAlive = false;
            ZveiAliveIntervalMsecs = 0;
            Type = null;
            Version = null;
            MajorVersion = null;
            MinorVersion = null;
            _supportedParams = new List<ModelParam>();
            _supportedUIParams = new List<UIModelParamInfo>();
            _supportedSequenceParams = new List<SequenceModelParam>();
            _supportedActivityCauses = new List<DeviceActivityCauses>();
            _ccaCiaAssociations = new List<CcaCiaAssociations>();
            OperationMap = EmptyDeviceOperationMap.Instance;

            _calibri = new List<Calibro>();

            ManufacturerDescription = Manufacturer.UNDEFINED;
            VolumeFractionDigits = null;
            VolumeIntegerDigits = null;

            LeakageTestMinDurationSec = null;
            LeakageTestMaxDurationSec = null;
            LeakageTestMinFlowLh = null;
            LeakageTestMaxFlowLh = null;
            MetrologicalLogBookProfileEntriesMaxCount = 0;
            MetrologicalLogBookProfileMaxBufferLength = 0;
            EventLogBookProfileEntriesMaxCount = 0;
            EventLogBookProfileMaxBufferLength = 0;
            DailyLoadProfileEntriesMaxCount = 0;
            DailyLoadProfileMaxBufferLength = 0;
            PM1LogBookProfileMaxBufferLength = 0;
            WakeUpDurationMinutes = DefaultWakeUpDurationMinutes;
            FrameCounterShift = DefaultFrameCounterShift;

            CommunicationTestAfterWritingDelaySeconds = DefaultCommunicationTestAfterWritingDelaySeconds;
            ManufacturerID = null;
            User0 = null;
            User0Password = null;
            KeyGarante = null;
            KeyC = null;
            KeyT = null;

            SupportVersioning = false;

            PrimaryBatteryInitialCapacity = null;
            SecondaryBatteryInitialCapacity = null;

            SacManualCommunicationDefaultDelay = 0;
            SacManualCommunicationDefaultPushIndex = 0;

            DeviceModules.Clear();
            Manufacturers.Clear();
        }

        public IDeviceModel GetValuesFrom(IDeviceModel other)
        {
            if (other != null)
            {
                Service = other.Service;
                Name = other.Name;
                ModelVersion = other.ModelVersion;
                Protocol = other.Protocol;
                ProtocolVersion = other.ProtocolVersion;
                ModelType = other.ModelType;
                CommProfile.Value = other.CommProfile.Value;
                BaudRates = other.BaudRates;
                StopBits = other.StopBits;
                Handshake = other.Handshake;
                KeepConnectionOpened = other.KeepConnectionOpened;
                KeepPhysicalLayerOpened = other.KeepPhysicalLayerOpened;
                SkipReleaseAssociation = other.SkipReleaseAssociation;
                KeepZveiAlive = other.KeepZveiAlive;
                ZveiAliveIntervalMsecs = other.ZveiAliveIntervalMsecs;
                Type = other.Type;
                Version = other.Version;
                MajorVersion = other.MajorVersion;
                MinorVersion = other.MinorVersion;
                _supportedParams = new List<ModelParam>(other.ModelParams());
                _supportedUIParams = new List<UIModelParamInfo>(other.SupportedUIModelParams());
                _supportedSequenceParams = new List<SequenceModelParam>(other.SupportedSequenceModelParams());
                _supportedActivityCauses = new List<DeviceActivityCauses>(other.SupportedActivityCauses());
                _ccaCiaAssociations = new List<CcaCiaAssociations>(other.CcaCiaAssociations());
                OperationMap = other.OperationMap;
                FrameCounterShift = other.FrameCounterShift;

                _calibri = other.Calibri();

                LeakageTestMinDurationSec = other.LeakageTestMinDurationSec;
                LeakageTestMaxDurationSec = other.LeakageTestMaxDurationSec;
                LeakageTestMinFlowLh = other.LeakageTestMinFlowLh;
                LeakageTestMaxFlowLh = other.LeakageTestMaxFlowLh;
                MetrologicalLogBookProfileEntriesMaxCount = other.MetrologicalLogBookProfileEntriesMaxCount;
                MetrologicalLogBookProfileMaxBufferLength = other.MetrologicalLogBookProfileMaxBufferLength;
                EventLogBookProfileEntriesMaxCount = other.EventLogBookProfileEntriesMaxCount;
                EventLogBookProfileMaxBufferLength = other.EventLogBookProfileMaxBufferLength;
                DailyLoadProfileEntriesMaxCount = other.DailyLoadProfileEntriesMaxCount;
                DailyLoadProfileMaxBufferLength = other.DailyLoadProfileMaxBufferLength;
                PM1LogBookProfileMaxBufferLength = other.PM1LogBookProfileMaxBufferLength;
                WakeUpDurationMinutes = other.WakeUpDurationMinutes;
                CommunicationTestAfterWritingDelaySeconds = other.CommunicationTestAfterWritingDelaySeconds;
                ManufacturerID = other.ManufacturerID;
                User0 = other.User0;
                User0Password = other.User0Password;
                KeyGarante = other.KeyGarante;
                KeyC = other.KeyC;
                KeyT = other.KeyT;
                DeviceModules.AddRange(other.DeviceModules);
                Manufacturers.AddRange(other.Manufacturers);

                ManufacturerDescription = other.ManufacturerDescription;
                VolumeFractionDigits = other.VolumeFractionDigits;
                VolumeIntegerDigits = other.VolumeIntegerDigits;

                SupportVersioning = other.SupportVersioning;

                PrimaryBatteryInitialCapacity = other.PrimaryBatteryInitialCapacity;
                SecondaryBatteryInitialCapacity = other.SecondaryBatteryInitialCapacity;

                SacManualCommunicationDefaultDelay = other.SacManualCommunicationDefaultDelay;
                SacManualCommunicationDefaultPushIndex = other.SacManualCommunicationDefaultPushIndex;
            }

            return this;
        }

        public Manufacturer ManufacturerDescription { get; protected set; }

        public int? VolumeFractionDigits { get; protected set; }

        public int? VolumeIntegerDigits { get; protected set; }

        public virtual DeviceModelNames Name { get; set; }

        public virtual DeviceModelVersions ModelVersion { get; set; }

        public bool IsUndefined { get { return Name == DeviceModelNames.UNDEFINED; } }

        public virtual PROTValues Protocol { get; set; }

        public ProtocolVersions ProtocolVersion { get; set; }

        public virtual ModelType ModelType { get; protected set; }

        public IValueInfo<CommunicationProfile> CommProfile { get; protected set; }

        public virtual int[] BaudRates { get; set; }

        public virtual StopBits StopBits { get; set; }

        public virtual Handshake Handshake { get; set; }

        public virtual ushort FrameCounterShift { get; set; }

        public bool KeepConnectionOpened { get; set; }

        public bool KeepPhysicalLayerOpened { get; set; }

        public bool SkipReleaseAssociation { get; protected set; }

        public bool KeepZveiAlive { get; set; }

        public int ZveiAliveIntervalMsecs { get; set; }

        public virtual int? WakeUpDurationMinutes { get; protected set; }
        public int WakeUpDurationMinutesOrDefault
        {
            get
            {
                int duration = WakeUpDurationMinutes ?? DefaultWakeUpDurationMinutes;
                return duration;
            }
        }
        public virtual int CommunicationTestAfterWritingDelaySeconds { get; protected set; }

        public virtual string ManufacturerID { get; set; }

        public virtual string Type { get; protected set; }

        public virtual string Version { get; protected set; }

        public virtual string MajorVersion { get; set; }

        public virtual string MinorVersion { get; set; }

        public virtual List<string> DeviceModules { get; protected set; }

        public virtual List<string> Manufacturers { get; protected set; }

        public virtual DeviceModel AddDeviceModule(string deviceModule) { DeviceModules.Add(deviceModule); return this; }

        public virtual DeviceModel UseWakeUpDurationMinutes(int? value) { WakeUpDurationMinutes = value; return this; }

        public virtual DeviceModel UseCommunicationTestAfterWritingDelaySeconds(int value) { CommunicationTestAfterWritingDelaySeconds = value; return this; }

        public virtual DeviceModel UseType(string value) { Type = value; return this; }

        public virtual DeviceModel UseVersion(string value) { Version = value; return this; }

        public virtual int MetrologicalLogBookProfileEntriesMaxCount { get; protected set; }

        public virtual DeviceModel UseMetrologicalLogBookProfileEntriesMaxCount(int value) { MetrologicalLogBookProfileEntriesMaxCount = value; return this; }

        public virtual int MetrologicalLogBookProfileMaxBufferLength { get; protected set; }

        public virtual DeviceModel UseMetrologicalLogBookProfileMaxBufferLength(int value) { MetrologicalLogBookProfileMaxBufferLength = value; return this; }

        public virtual int EventLogBookProfileEntriesMaxCount { get; protected set; }

        public virtual DeviceModel UseEventLogBookProfileEntriesMaxCount(int value) { EventLogBookProfileEntriesMaxCount = value; return this; }

        public virtual int EventLogBookProfileMaxBufferLength { get; protected set; }

        public virtual DeviceModel UseEventLogBookProfileMaxBufferLength(int value) { EventLogBookProfileMaxBufferLength = value; return this; }

        public virtual int DailyLoadProfileEntriesMaxCount { get; protected set; }

        public virtual DeviceModel UseDailyLoadProfileEntriesMaxCount(int value) { DailyLoadProfileEntriesMaxCount = value; return this; }

        public virtual int DailyLoadProfileMaxBufferLength { get; protected set; }

        public virtual DeviceModel UseDailyLoadProfileMaxBufferLength(int value) { DailyLoadProfileMaxBufferLength = value; return this; }

        public virtual int PM1LogBookProfileMaxBufferLength { get; protected set; }

        public virtual DeviceModel UsePM1LogBookProfileMaxBufferLength(int value) { PM1LogBookProfileMaxBufferLength = value; return this; }

        public virtual int? LeakageTestMinFlowLh { get; protected set; }
        public virtual int? LeakageTestMaxFlowLh { get; protected set; }

        public virtual DeviceModel UseLeakageTestFlowLh(int min, int max) { LeakageTestMinFlowLh = min; LeakageTestMaxFlowLh = max; return this; }

        public virtual int? LeakageTestMinDurationSec { get; protected set; }
        public virtual int? LeakageTestMaxDurationSec { get; protected set; }

        public virtual DeviceModel UseLeakageTestDurationSec(int min, int max) { LeakageTestMinDurationSec = min; LeakageTestMaxDurationSec = max; return this; }

        public virtual int TraceLoadProfileMaxBufferLength { get; protected set; }

        public virtual DeviceModel UseTraceLoadProfileMaxBufferLength(int value) { TraceLoadProfileMaxBufferLength = value; return this; }

        public virtual int MonthlyLoadProfileMaxBufferLength { get; protected set; }

        public virtual DeviceModel UseMonthlyLoadProfileMaxBufferLength(int value) { MonthlyLoadProfileMaxBufferLength = value; return this; }

        public DeviceOperationMap OperationMap { get; private set; }

        public string User0 { get; set; }
        public byte[] User0Password { get; set; }
        public string KeyGarante { get; set; }
        public string KeyC { get; set; }
        public string KeyT { get; set; }

        public bool SupportVersioning { get; set; }

        public DeviceService Service { get; private set; }

        public virtual int? PrimaryBatteryInitialCapacity { get; set; }
        public virtual int? SecondaryBatteryInitialCapacity { get; set; }

        public ushort SacManualCommunicationDefaultDelay { get; protected set; }
        public byte SacManualCommunicationDefaultPushIndex { get; protected set; }

        public void Attach(DeviceOperationMap operationMap)
        {
            OperationMap = operationMap;
        }

        public List<ModelParam> ModelParams()
        {
            return new List<ModelParam>(_supportedParams);
        }

        public List<UIModelParamInfo> SupportedUIModelParams()
        {
            return new List<UIModelParamInfo>(_supportedUIParams);
        }

        public List<SequenceModelParam> SupportedSequenceModelParams()
        {
            return new List<SequenceModelParam>(_supportedSequenceParams);
        }

        public List<DeviceActivityCauses> SupportedActivityCauses()
        {
            return new List<DeviceActivityCauses>(_supportedActivityCauses);
        }

        public List<Calibro> Calibri()
        {
            return new List<Calibro>(_calibri);
        }

        public List<CcaCiaAssociations> CcaCiaAssociations()
        {
            return new List<CcaCiaAssociations>(_ccaCiaAssociations);
        }

        protected void RemoveUIModelParam(UIModelParam uiMp)
        {
            var item = _supportedUIParams.Find(x => x.UIParam == uiMp);
            if (item != null)
                _supportedUIParams.Remove(item);
        }

        public bool Supports(ModelParam mp)
        {
            return _supportedParams.Contains(mp);
        }

        public bool Supports(UIModelParam uiMp)
        {
            return Supports(uiMp, ModelParamMode.ReadWrite);
        }

        public bool Supports(UIModelParam uiMp, ModelParamMode mode)
        {
            return _supportedUIParams.FirstOrDefault(x => x.UIParam == uiMp).With(x => x.SupportsMode(mode));
        }

        public bool Supports(SequenceModelParam seqMP)
        {
            return _supportedSequenceParams.Contains(seqMP);
        }

        public bool Supports(DeviceOperationType operationType)
        {
            return OperationMap.IsOperationSupported(operationType, this);
        }

        public bool Supports(DeviceActivityCauses activityCause)
        {
            return _supportedActivityCauses.Contains(activityCause);
        }

        public override string ToString()
        {
            return string.Format("{0}, {1}, {2}, {3} Manu:{4}, Type:{5}, Version:{6} ", Name, ModelVersion, Protocol, CommProfile.Value, ManufacturerID, Type, Version);
        }
    }
}