using RETIAMM.Common.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Common.Security;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Attributes;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.WorkOrder;

namespace RETIAMM.Common.Devices
{
    public class DeviceIdentity : IDeviceIdentity
    {
        public DeviceIdentity()
            : this(null, null)
        {
        }

        public DeviceIdentity(string idn, IDeviceModel model)
            : this(idn, null, 0, 0, null, model)
        {
        }

        public DeviceIdentity(string idn, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string meteringPointID, IDeviceModel model)
            : this(idn, serialNumber, imFrameCounter, mgFrameCounter, meteringPointID, model, null, null, null, null, null)
        {
        }

        public DeviceIdentity(string idn, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string meteringPointID, IDeviceModel model, string deviceID, string manufacturerID)
            : this(idn, serialNumber, imFrameCounter, mgFrameCounter, meteringPointID, model, deviceID, manufacturerID, null, null, null)
        {
        }

        public DeviceIdentity(string idn, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string meteringPointID,
                                IDeviceModel model, string deviceID, string manufacturerID,
                                string metrologicalFirmwareVersion, string nonMetrologicalFirmwareVersion, string firmwareVersion)
        {
            Initialize(idn, serialNumber, imFrameCounter, mgFrameCounter, meteringPointID, model, deviceID, manufacturerID, metrologicalFirmwareVersion, nonMetrologicalFirmwareVersion, firmwareVersion);
        }

        private void Initialize(string idn, string serialNumber, uint imFrameCounter, uint mgFrameCounter, string meteringPointID,
                                IDeviceModel model, string deviceID, string manufacturerID,
                                string metrologicalFirmwareVersion, string nonMetrologicalFirmwareVersion, string firmwareVersion)
        {
            Idn = idn;
            Profile = PROFValues.Manutentore;

            SerialNumber = new DeviceValue<string>(SerialNumberArgs.PropertyName, false);
            SerialNumber.SetValue(serialNumber, !serialNumber.IsNullOrWhiteSpace() ? null : new MissingValueException());

            IMFrameCounter = new DeviceValue<uint>("IMFrameCounter", false);
            IMFrameCounter.SetValue(imFrameCounter, imFrameCounter > 0 ? null : new MissingValueException());

            MGFrameCounter = new DeviceValue<uint>("MGFrameCounter", false);
            MGFrameCounter.SetValue(mgFrameCounter, mgFrameCounter > 0 ? null : new MissingValueException());

            MeteringPointID = new DeviceValue<string>(MeteringPointIDArgs.PropertyName, false);
            MeteringPointID.SetValue(meteringPointID, !meteringPointID.IsNullOrWhiteSpace() ? null : new MissingValueException());

            Model = new DeviceModel(Manufacturer.UNDEFINED, DeviceModelNames.UNDEFINED,
                                    PROTValues.UNDEFINED, ProtocolVersions.UNDEFINED,
                                    ModelType.Unknown, CommunicationProfile.Undefined,
                                    new ModelParam[] { },
                                    new UIModelParamInfo[] { },
                                    new SequenceModelParam[] { SequenceModelParam.SEQUENCE_IDENTIFICATION, },
                                    new DeviceActivityCauses[] { },
                                    new Calibro[] { }
                                    );
            Model.GetValuesFrom(model);

            Keys = DeviceKeys.Create(DeviceKeysOrigin.None);

            MetrologicalFirmwareVersion = new DeviceValue<string>("MetrologicalFirmwareVersion", false);
            MetrologicalFirmwareVersion.SetValue(metrologicalFirmwareVersion, !metrologicalFirmwareVersion.IsNullOrWhiteSpace() ? null : new MissingValueException());

            NonMetrologicalFirmwareVersion = new DeviceValue<string>("NonMetrologicalFirmwareVersion", false);
            NonMetrologicalFirmwareVersion.SetValue(nonMetrologicalFirmwareVersion, !nonMetrologicalFirmwareVersion.IsNullOrWhiteSpace() ? null : new MissingValueException());

            FirmwareVersionH = new DeviceValue<string>("MiniDLFirmwareVersionH");
            FirmwareVersionHAsBytes = new DeviceValue<byte[]>("MiniDLFirmwareVersionHAsBytes");
            FirmwareVersionL = new DeviceValue<string>("MiniDLFirmwareVersionL");
            FirmwareVersionLAsBytes = new DeviceValue<byte[]>("MiniDLFirmwareVersionLAsBytes");

            FirmwareVersion = new DeviceValue<string>("NonMetrologicalFirmwareVersion", false);
            FirmwareVersion.SetValue(firmwareVersion, !firmwareVersion.IsNullOrWhiteSpace() ? null : new MissingValueException());

            DeviceID = new DeviceValue<string>("DeviceID", false);
            DeviceID.SetValue(deviceID, !deviceID.IsNullOrWhiteSpace() ? null : new MissingValueException());

            ManufacturerID = new DeviceValue<string>("ManufacturerID", false);
            ManufacturerID.SetValue(manufacturerID, !manufacturerID.IsNullOrWhiteSpace() ? null : new MissingValueException());

            CanChangeDeviceModel = true;

            CommSessionData = new DeviceCommSessionData(this);
        }

        public virtual string Idn { get; set; }

        public virtual PROFValues Profile { get; protected set; }

        public IDeviceKeys Keys { get; protected set; }

        public static ValueInfoPropertyChangedEventArgs SerialNumberArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceIdentity>(x => x.SerialNumber);
        public IDeviceValue<string> SerialNumber { get; protected set; }

        public IDeviceValue<uint> IMFrameCounter { get; protected set; }
        public IDeviceValue<uint> MGFrameCounter { get; protected set; }

        public static ValueInfoPropertyChangedEventArgs MeteringPointIDArgs = ValueInfoPropertyChangedEventArgs.Create<DeviceIdentity>(x => x.MeteringPointID);
        [MeteringPointIDMaxLength(14, 20)]
        public IDeviceValue<string> MeteringPointID { get; protected set; }

        public IDeviceValue<string> MetrologicalFirmwareVersion { get; protected set; }
        public IDeviceValue<string> NonMetrologicalFirmwareVersion { get; protected set; }

        public IDeviceValue<string> FirmwareVersionH { get; protected set; }
        public IDeviceValue<byte[]> FirmwareVersionHAsBytes { get; protected set; }
        public IDeviceValue<string> FirmwareVersionL { get; protected set; }
        public IDeviceValue<byte[]> FirmwareVersionLAsBytes { get; protected set; }

        public IDeviceValue<string> FirmwareVersion { get; protected set; }

        public IDeviceValue<string> DeviceID { get; protected set; }
        public IDeviceValue<string> ManufacturerID { get; protected set; }

        public IDeviceModel Model { get; protected set; }

        public IDeviceModel Calibro { get; protected set; }

        public bool CanChangeDeviceModel { get; set; }

        public DeviceCommSessionData CommSessionData { get; protected set; }

        public virtual bool IsWellFormed
        {
            get
            {
                bool isWellFormed = Model != null
                                        && !Model.IsUndefined
                                        && (!Model.Supports(ModelParam.KEYS_FOR_AUTHENTICATION)
                                            || Keys.With(x => x.HasKeyT)
                                            || Keys.With(x => x.HasKeyC)
                                            || Keys.With(x => x.HasPWD0)
                                            )
                                        && !SerialNumber.Value.IsNullOrEmpty() && SerialNumber.IsValid;

                return isWellFormed;
            }
        }

        public virtual void Clear()
        {
            Idn = null;
            Profile = PROFValues.Manutentore;
            SerialNumber.Invalidate();
            IMFrameCounter.Invalidate();
            MGFrameCounter.Invalidate();
            MeteringPointID.Invalidate();
            Keys.Clear();
            Model.Clear();
            MetrologicalFirmwareVersion.Invalidate();
            NonMetrologicalFirmwareVersion.Invalidate();
            FirmwareVersionH.Invalidate();
            FirmwareVersionHAsBytes.Invalidate();
            FirmwareVersionL.Invalidate();
            FirmwareVersionLAsBytes.Invalidate();
            FirmwareVersion.Invalidate();

            DeviceID.Invalidate();
            ManufacturerID.Invalidate();
            CanChangeDeviceModel = true;

            CommSessionData.Clear();
        }

        public virtual IDeviceIdentity GetValuesFrom(IDeviceIdentity other)
        {
            if (other != null)
            {
                Idn = other.Idn;
                Profile = other.Profile;
                SerialNumber.SetValue(other.SerialNumber.Value, other.SerialNumber.ValueException, other.SerialNumber.IsExpected);
                IMFrameCounter.SetValue(other.IMFrameCounter.Value, other.IMFrameCounter.ValueException, other.IMFrameCounter.IsExpected);
                MGFrameCounter.SetValue(other.MGFrameCounter.Value, other.MGFrameCounter.ValueException, other.MGFrameCounter.IsExpected);
                MeteringPointID.SetValue(other.MeteringPointID.Value, other.MeteringPointID.ValueException, other.MeteringPointID.IsExpected);
                Model.GetValuesFrom(other.Model);
                Keys.GetValuesFrom(other.Keys);

                MetrologicalFirmwareVersion.SetValue(other.MetrologicalFirmwareVersion.Value, other.MetrologicalFirmwareVersion.ValueException);
                NonMetrologicalFirmwareVersion.SetValue(other.NonMetrologicalFirmwareVersion.Value, other.NonMetrologicalFirmwareVersion.ValueException);
                FirmwareVersionH.SetValue(other.FirmwareVersionH.Value, other.FirmwareVersionH.ValueException);
                FirmwareVersionHAsBytes.SetValue(other.FirmwareVersionHAsBytes.Value, other.FirmwareVersionHAsBytes.ValueException);
                FirmwareVersionL.SetValue(other.FirmwareVersionL.Value, other.FirmwareVersionL.ValueException);
                FirmwareVersionLAsBytes.SetValue(other.FirmwareVersionLAsBytes.Value, other.FirmwareVersionLAsBytes.ValueException);
                FirmwareVersion.SetValue(other.FirmwareVersion.Value, other.FirmwareVersion.ValueException);

                DeviceID.SetValue(other.DeviceID.Value, other.DeviceID.ValueException);
                ManufacturerID.SetValue(other.ManufacturerID.Value, other.ManufacturerID.ValueException);

                CanChangeDeviceModel = other.CanChangeDeviceModel;

                CommSessionData.GetValuesFrom(other.CommSessionData);
            }

            return this;
        }

        public override string ToString()
        {
            return string.Format("SN:{0}, MeteringPointID:{1}, Model:{2}, Keys:{3}", SerialNumber.Value, MeteringPointID.Value, Model, Keys);
        }
    }
}