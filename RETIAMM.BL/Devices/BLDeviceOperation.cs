using DBEnum;
using SimpleOrm;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using RETIAMM.Contracts;
using RETIAMM.Contracts.Comm;

namespace RETIAMM.BL.Devices
{
    public class BLDeviceOperation : IDeviceOperation
    {
        private string _description;

        public BLDeviceOperation()
        {
            IsPending = true;
            IsCritical = true;
        }

        public BLDeviceOperation(IDeviceSequence parent, DeviceOperationType operationType)
            : this()
        {
            Initialize(parent, operationType);
        }

        private void Initialize(IDeviceSequence parent, DeviceOperationType operationType)
        {
            OperationType = operationType;
            AttachParent(parent);
            BuildOperationTypeDescription();
        }

        public void AttachParent(IDeviceSequence parent)
        {
            Parent = parent;
            KID = Parent.Parent.Idt;
            OperationInfo = parent.Parent.Device.Model.OperationMap.GetOperationInfo(OperationType);
        }

        [XmlIgnore()]
        public IDeviceSequence Parent { get; protected set; }

        [XmlIgnore()]
        [Load(true)]
        [IdentityColumn()]
        public long IDT { get; set; }

        [XmlIgnore()]
        [Load(true)]
        public long KID { get; set; }

        [XmlIgnore()]
        [Column("COD")]
        public DeviceOperationType OperationType { get; set; }

        [XmlIgnore()]
        public DeviceOperationActionType OperationActionType
        {
            get
            {
                if (OperationType.ToString().EndsWith("_G"))
                    return DeviceOperationActionType.Read;
                else if (OperationType.ToString().EndsWith("_S"))
                    return DeviceOperationActionType.Write;
                else if (OperationType.ToString().EndsWith("_A"))
                    return DeviceOperationActionType.Action;
                else if (OperationType.ToString().EndsWith("_T"))
                    return DeviceOperationActionType.ImageTransfer;
                else if (OperationType.ToString().EndsWith("_P"))
                    return DeviceOperationActionType.PreProtected;
                else if (OperationType.ToString().EndsWith("_R"))
                    return DeviceOperationActionType.ReadWithAccessParameters;
                else
                    throw new InvalidOperationException();
            }
        }

        [XmlElement("code")]
        public string OperationTypeDBValue { get { return DBEnum<DeviceOperationType>.GetDBValue(OperationType); } set {; } }

        [XmlIgnore()]
        public DeviceOperationInfo OperationInfo { get; private set; }

        [XmlIgnore()]
        public string Description { get { return _description; } }

        public void AssignDescription(string description)
        {
            _description = description;
        }

        private void BuildOperationTypeDescription()
        {
            _description = Resources.Contracts.ResourcesHelper.GetLocalizedDBDescription(OperationType);
        }

        [XmlElement("message")]
        [Column("DES")]
        public string ResultDescription { get; set; }

        [XmlIgnore()]
        public string ResultShortDescription { get; set; }

        [XmlElement("result")]
        public string ResultDBValue { get { return DBEnum<DeviceOperationResult>.GetDBValue(Result); } set {; } }

        [XmlIgnore()]
        [Column("RES")]
        public DeviceOperationResult Result { get; set; }

        [XmlIgnore()]
        public bool IsPending { get; private set; }

        [XmlIgnore()]
        public bool IsExecuted { get; protected set; }

        [XmlIgnore()]
        public bool IsCritical { get; set; }

        [XmlIgnore()]
        public bool IsMandatory { get; set; }

        [XmlIgnore()]
        public bool IsSuccessfulOrUnapplicable { get { return Result == DeviceOperationResult.Successful || Result == DeviceOperationResult.Unapplicable; } }

        [Load(true)]
        [StringDate(14)]
        [XmlIgnore()]
        public DateTime? DATE { get; set; }

        [XmlElement("date")]
        public string DateDescription { get { return DATE.PackDateTime(); } set {; } }

        public void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription)
        {
            SetResult(result, isExecuted, resultDescription, resultDescription);
        }

        public void SetResult(DeviceOperationResult result, bool isExecuted, string resultDescription, string resultShortDescription)
        {
            Result = result;
            IsPending = false;
            IsExecuted = isExecuted;
            ResultDescription = resultDescription;
            ResultShortDescription = resultShortDescription;
            DATE = DateTime.Now;
        }

        public void SetResultAsNotNecessary()
        {
            SetResult(DeviceOperationResult.Successful, false, RETIAMM.Resources.Contracts.Resources.DeviceOperationSkippedBecauseNotNecessary);
        }

        public void SetResultAsNotApplicable()
        {
            SetResult(DeviceOperationResult.Unapplicable, false, RETIAMM.Resources.Contracts.Resources.DeviceOperationSkippedBecauseNotApplicable);
        }

        public void SetInPending(bool value)
        {
            IsPending = value;
        }

        public IDeviceOperation GetValuesFrom(IDeviceOperation other)
        {
            if (other != null)
            {
                Parent = other.Parent;
                IDT = other.IDT;
                KID = other.KID;
                OperationType = other.OperationType;
                OperationTypeDBValue = other.OperationTypeDBValue;
                OperationInfo = other.OperationInfo;
                ResultDescription = other.ResultDescription;
                ResultShortDescription = other.ResultShortDescription;
                ResultDBValue = other.ResultDBValue;
                Result = other.Result;
                IsPending = other.IsPending;
                IsExecuted = other.IsExecuted;
                IsCritical = other.IsCritical;
                IsMandatory = other.IsMandatory;
                DATE = other.DATE;
                DateDescription = other.DateDescription;
            }

            return this;
        }

        public override string ToString()
        {
            string info = string.Format("{0}, {1}, Pending:{2}, Executed:{3}, Result:{4}", OperationType, Description, IsPending, IsExecuted, Result);
            return info;
        }
    }
}