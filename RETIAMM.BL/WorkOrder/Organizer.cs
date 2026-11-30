using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SimpleOrm;
using DBEnum;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts.Attributes;
using RETIAMM.Common.Extensions;
using RETIAMM.Common.Devices;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.BL.Devices.Models;
using RETIAMM.Contracts.IValue;
using RETIAMM.Common.IValue;

namespace RETIAMM.BL.WorkOrder
{
    public class Organizer : DeviceIdentity
    {
        public Organizer()
            : base(null, KnownDeviceModels.Instance.GetUndefinedDeviceModel())
        {
            Initialize();
        }

        private void Initialize()
        {
            Disco = new ValueInfo<string>(null, "Disco");
        }

        public enum OriginValues
        {
            [DBValue("M")]
            ManuallyInserted,
            [DBValue("S")]
            SAC,
            [DBValue("I")]
            Imported
        }

        [IdentityColumn()]
        [Load(true)]
        public long IDT { get; set; }

        [Load(true)]
        public string IDN { get; set; }

        public override string Idn
        {
            get { return IDN; }
            set { IDN = value; }
        }

        [Load(true)]
        public PROFValues PROF { get; set; }

        public override PROFValues Profile
        {
            get { return PROF; }
            protected set { PROF = value; }
        }

        [Load(true)]
        [MaxLength(100)]
        public string CODRIF { get; set; }

        [Load(true)]
        [MaxLength(4000)]
        public string IDTLL { get { return SerialNumber.Value; } set { SerialNumber.SetValue(value); } }

        [Load(true)]
        [MaxLength(4000)]
        public string SNCONT { get; set; }

        [Load(true)]
        [MaxLength(20)]
        protected string PDR { get { return MeteringPointID.Value; } set { MeteringPointID.SetValue(value); } } //TODO: rinominare la colonna del DB - PDR ->MPID

        [Load(true)]
        public string MOD { get { return Model.Name.ToString(); } set { UpdateModel(value); } }

        private void UpdateModel(string modelNameDBValue)
        {
            IDeviceModel model = KnownDeviceModels.Instance.GetKnownDeviceModel(modelNameDBValue);
            Model.GetValuesFrom(model);
        }

        [Load(true)]
        public PROTValues PROT { get { return Model.Protocol; } set { Model.Protocol = value; } }

        [Load(true)]
        public string KEYT { get { return Keys.KEYT; } set { Keys.KEYT = value; } }

        public string KEYC { get { return Keys.KEYC; } set { Keys.KEYC = value; } }

        [Load(true)]
        public string USN0 { get { return Keys.USN0; } set { Keys.USN0 = value; } }

        [Load(true)]
        public string PWD0 { get { return null; /*//EX999 Keys.PWD0*/; } set { /* //EX999  Keys.PWD0 = value;*/ } }

        [Load(true)]
        public string USN1 { get { return Keys.USN1; } set { Keys.USN1 = value; } }

        [Load(true)]
        public string PWD1 { get { return Keys.PWD1; } set { Keys.PWD1 = value; } }

        [Load(true)]
        [MaxLength(4000)]
        protected string DISCO
        {
            get { return Disco.Value; }
            set { Disco.SetValue(value); }
        }

        public IValueInfo<string> Disco { get; private set; }

        [Load(true)]
        [StringDate(8)]
        public DateTime? RequestDate { get; set; }

        [Load(true)]
        [MaxLength(4000)]
        public string RequestAddress { get; set; }

        [Load(true)]
        public RequestStatusValues? RequestStatus { get; set; }

        [Load(true)]
        [MaxLength(100)]
        public string CODPRA { get; set; }

        [Load(true)]
        public string SENTDATE { get; set; }

        [Load(true)]
        public OriginValues Origin { get; set; }

        [Load(true)]
        [StringDate(12)]
        public DateTime? CompletionDate { get; set; }

        [Load(true)]
        public string KOP { get; set; }

        public Organizer ShallowCopy()
        {
            Organizer shallowCopy = (Organizer)this.MemberwiseClone();
            return shallowCopy;
        }

        public override string ToString()
        {
            return string.Format("{0}, {1}, {2}, {3}, {4} ", IDN, SerialNumber.Value, MeteringPointID.Value, Model.Name, RequestStatus);
        }
    }
}
