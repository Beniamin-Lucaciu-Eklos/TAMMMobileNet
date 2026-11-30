using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using RETIAMM.BL.Devices;
using RETIAMM.BL.Settings;
using RETIAMM.BL.Import;
using DBEnum;
using System.ComponentModel;
using RETIAMM.Contracts.Devices;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Security;
using RETIAMM.Contracts.WorkOrder;
using RETIAMM.BL.Helpers;
using RETIAMM.Common;
using SimpleOrm;
using RETIAMM.BL.WorkOrder.Activities;
using RETIAMM.Contracts.Comm.Layers;
using RETIAMM.BL.Devices.Readings;

namespace RETIAMM.BL.WorkOrder
{
    public class BLWorkOrder : IWorkOrder
    {
        public enum SymbolNames
        {
            [DBValue("GM")]
            GM,
            [DBValue("GW")]
            GW,
            [DBValue("GL")]
            GL
        }

        private List<IDeviceActivity> _activities;

        public static T Import<T>(string idn, string kop, string xmlPathFileName, string xsdsPath, DeviceActivityCauses cauForImportedParameters) where T : BLWorkOrder, new()
        {
            WorkOrderXmlImporter importer = XmlImporterFactory.CreateWorkOrderXmlImporter(idn, kop, xmlPathFileName, xsdsPath, cauForImportedParameters);
            importer.DoIt();

            T workOrder = CreateCore<T>(importer.Organizer, importer.OrganizerRowsEntries,
                                        importer.OrganizerRowsEntries.First(x => x.CAU == cauForImportedParameters));

            return workOrder;
        }

        public static T Create<T>(string idn, string kop, IDeviceIdentity identity) where T : BLWorkOrder, new()
        {
            Organizer organizer = CreateOrganizer(idn, kop);
            organizer.GetValuesFrom(identity);

            T workOrder = CreateCore<T>(organizer, new List<OrganizerRows>(), null);
            return workOrder;
        }

        private static T CreateCore<T>(Organizer organizer, List<OrganizerRows> activitiesDB, OrganizerRows odlValues) where T : BLWorkOrder, new()
        {
            T workOrder = new T();
            workOrder.Initialize(organizer, activitiesDB);
            if (odlValues != null)
                workOrder.OdlValues.GetValuesFrom(odlValues);
            return workOrder;
        }

        public BLWorkOrder()
        {
        }

        public BLWorkOrder(Organizer organizer, List<OrganizerRows> activitiesDB)
        {
            Initialize(organizer, activitiesDB);
        }

        private void Initialize(Organizer organizer, List<OrganizerRows> activitiesDB)
        {
            Organizer = organizer;
            OdlValues = new OrganizerRows();
            OdlValues.IDN = Organizer.IDN;
            OdlValues.KID = Organizer.IDT;

            Device = new BLDevice(this, Organizer.Model);
            Device.GetValuesFrom(Organizer);
            BuildActivitiesByDB(activitiesDB);
        }

        private static Organizer CreateOrganizer(string idn, string kop)
        {
            Organizer organizer = new Organizer();
            organizer.IDN = idn;
            organizer.KOP = kop;
            organizer.RequestDate = DateTime.Now;
            organizer.RequestStatus = RequestStatusValues.OEStatusNew;
            return organizer;
        }

        public virtual void UpdateIdentity(IDeviceIdentity identity)
        {
            Organizer.GetValuesFrom(identity);
            Device.GetValuesFrom(identity);
        }

        public void UpdateKeys(IDeviceKeys keys)
        {
            Organizer.Keys.GetValuesFrom(keys);
            Device.Keys.GetValuesFrom(keys);
        }

        public Organizer Organizer { get; protected set; }

        public IOrganizerRows OdlValues { get; protected set; }

        public IDevice Device { get; protected set; }

        IDevice IWorkOrder.Device { get { return Device; } }

        public bool IsFake { get; set; }

        public bool IsNew { get { return Organizer.IDT == 0; } }

        public bool IsEditable
        {
            get
            {
                return Organizer.RequestStatus == RequestStatusValues.OEStatusNew
                    || Organizer.RequestStatus == RequestStatusValues.OEStatusProcessing;
            }
        }

        public bool IsPartial
        {
            get { return !IsNew && !HasRequiredDataForCompletion(); }
        }

        public bool IsComplete()
        {
            return Organizer.RequestStatus == RequestStatusValues.OEStatusCompleted;
        }

        public bool CanComplete()
        {
            return HasRequiredDataForCompletion()
                    && IsEditable
                    && Activities.Count() > 0
                    && AreAllMandatoryActivitiesCompleted;
        }

        public bool HasRequiredDataForCompletion()
        {
            return HasRequiredDataForCompletion(Organizer.IDTLL, Organizer.MeteringPointID.Value, Organizer.Model);
        }

        public static bool HasRequiredDataForCompletion(string idtll, string meteringPointId, IDeviceModel model)
        {
            bool hasRequiredDataForCompletion = true;

            hasRequiredDataForCompletion &= !string.IsNullOrEmpty(idtll);
            
            hasRequiredDataForCompletion &= model != null;

            return hasRequiredDataForCompletion;
        }

        public void MoveToProcessingIfNeeded(bool saveAlso)
        {
            if (Organizer.RequestStatus == RequestStatusValues.OEStatusNew)
            {
                Organizer.RequestStatus = RequestStatusValues.OEStatusProcessing;
                if (saveAlso)
                    OrganizerDB.Save(Organizer);
            }
        }

        public virtual void MoveToComplete(bool saveAlso)
        {
            OrganizerDB.CompleteWorkOrder(Organizer, saveAlso);
        }

        public long Idt { get { return Organizer.IDT; } }

        public string IDTLL { get { return Organizer.IDTLL; } }

        public string Idn { get { return Organizer.IDN; } }

        public IDeviceValue<string> SerialNumber { get { return Organizer.SerialNumber; } }

        public IDeviceValue<string> MeteringPointID { get { return Organizer.MeteringPointID; } }

        public string SymbolName
        {
            get
            {
                string symbolName = null;

                if (Organizer.With(x => x.Model) != null)
                {
                    if (Organizer.Model.ModelType == ModelType.GdM)
                        symbolName = DBEnum<SymbolNames>.GetDBValue(SymbolNames.GM);

                    if (Organizer.Model.ModelType == ModelType.Gateway)
                        symbolName = DBEnum<SymbolNames>.GetDBValue(SymbolNames.GW);

                    if (Organizer.Model.ModelType == ModelType.DataLogger)
                        symbolName = DBEnum<SymbolNames>.GetDBValue(SymbolNames.GL);
                }

                return symbolName;

            }
        }

        public Exception Exception { get; set; }

        public IEnumerable<IDeviceActivity> Activities { get { return _activities; } }

        public IEnumerable<IDeviceActivity> MandatoryActivities { get { return Activities.Where(x => x.IsMandatory); } }

        IEnumerable<IDeviceActivity> IWorkOrder.Activities { get { return Activities; } }

        public string ActivitiesDescriptionFormatted { get { return string.Join(", ", _activities.Select(x => x.DB.CAUDescription).ToArray()); } }

        public bool AreAllMandatoryActivitiesCompleted
        {
            get
            {
                List<IDeviceActivity> mandatoryActivities = MandatoryActivities.ToList();
                bool areAllCompleted = mandatoryActivities.TrueForAll(x => x.DB.EsitoID != null);
                return areAllCompleted;
            }
        }

        public int CompletedActivitiesCount { get { return Activities.Where(x => x.DB.With(y => y.EsitoID) != null).Count(); } }

        public double CompletedActivitiesPercentage()
        {
            double percentage = Activities.Count() > 0 ? CompletedActivitiesCount * 100 / Activities.Count() : 0;
            return percentage;
        }

        public IDeviceActivity this[DeviceActivityCauses cau] { get { return _activities.FirstOrDefault(x => x.DB.CAU == cau); } }

        IDeviceActivity IWorkOrder.this[DeviceActivityCauses cau] { get { return this[cau]; } }

        private void BuildActivitiesByDB(List<OrganizerRows> activitiesDB)
        {
            _activities = activitiesDB.Select(activityDB => CreateBLDeviceActivity(activityDB)).ToList();
        }

        public bool ExistsActivity(DeviceActivityCauses activityCause)
        {
            return this[activityCause] != null;
        }

        public bool CanExecuteActivity(DeviceActivityCauses activityCause)
        {
            bool canExecute = IsDeviceActivityCauseSupported(activityCause, Organizer.Model, Organizer.IDN) && IsEditable;
            return canExecute;
        }

        public static bool IsDeviceActivityCauseSupported(DeviceActivityCauses activityCause, IDeviceModel model, string idn)
        {
            bool isSupported;
            bool isGDMDLMS = model.ModelType == ModelType.GdM && model.Protocol == PROTValues.DLMS;
            bool isGDMCTR = model.ModelType == ModelType.GdM && model.Protocol == PROTValues.CTR;
            bool isGDMIEC21 = model.ModelType == ModelType.GdM && model.Protocol == PROTValues.IEC21;
            bool isPP = model.CommProfile.Value == CommunicationProfile.PP4;
            bool isPM = model.CommProfile.Value == CommunicationProfile.PM1;
            bool isNBIoT = model.CommProfile.Value == CommunicationProfile.NBIoT;
            bool isTNVDevice = model.DeviceModules.Where(x => x == KnownSoftwareModules.TNV).Count() > 0;

            switch (activityCause)
            {
                case DeviceActivityCauses.CrossCall:
                case DeviceActivityCauses.VolumesAlignment:
                    {
                        bool isAuthorized = model.ModelType == ModelType.Gateway
                                 || model.ModelType == ModelType.DataLogger
                                 || (isGDMDLMS
                                     && isPP
                                     && model.DeviceModules
                                          .Where(x => x == KnownSoftwareModules.DIP)
                                          .Count() > 0
                                     && CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                              .Where(x => x == KnownSoftwareModules.DIP)
                                              .Count() > 0)
                                 || (isGDMDLMS
                                      && isPM
                                      && model.DeviceModules
                                         .Where(x => x == KnownSoftwareModules.DIM)
                                         .Count() > 0
                                      && CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                              .Where(x => x == KnownSoftwareModules.DIM)
                                              .Count() > 0)

                                || (isGDMDLMS
                                      && isNBIoT
                                      && model.DeviceModules
                                         .Where(x => x == KnownSoftwareModules.DIB)
                                         .Count() > 0
                                      && CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                              .Where(x => x == KnownSoftwareModules.DIB)
                                              .Count() > 0)

                                  || (isGDMDLMS
                                      && model.DeviceModules
                                          .Where(x => (x == KnownSoftwareModules.D10 || x == KnownSoftwareModules.D40))
                                          .Count() > 0
                                      && CFGNEGDB.CachedAuthorizedSoftwareModules(idn)
                                          .Where(x => (x == KnownSoftwareModules.D10 || x == KnownSoftwareModules.D40))
                                          .Count() > 0)

                                  || isGDMCTR
                                  || isGDMIEC21
                                  || isTNVDevice;

                        isSupported = isAuthorized && model.Supports(activityCause);
                        break;
                    }

                default:
                    isSupported = model.Supports(activityCause);
                    break;
            }

            return isSupported;
        }

        public virtual IDeviceActivity CreateActivityIfNeeded(DeviceActivityCauses activityCause)
        {
            IDeviceActivity activity;

            if (!ExistsActivity(activityCause))
            {
                OrganizerRows activityDB = CreateActivityDB(activityCause);
                activity = CreateBLDeviceActivity(activityDB);
                _activities.Add(activity);
            }
            else
                activity = this[activityCause];

            return activity;
        }

        public virtual IDeviceActivity CreateTemporaryActivity(DeviceActivityCauses activityCause)
        {
            OrganizerRows activityDB = CreateActivityDB(activityCause);
            var activity = CreateBLDeviceActivity(activityDB);
            activity.IsTemporary = true;
            return activity;
        }

        IDeviceActivity IWorkOrder.CreateTemporaryActivity(DeviceActivityCauses activityCause)
        {
            return CreateTemporaryActivity(activityCause);
        }

        private OrganizerRows CreateActivityDB(DeviceActivityCauses activityCause)
        {
            OrganizerRows activityDB = new OrganizerRows();
            activityDB.GetValuesFrom(OdlValues);
            activityDB.KID = Organizer.IDT;
            activityDB.IDN = Organizer.IDN;
            activityDB.CAU = activityCause;
            return activityDB;
        }

        private IDeviceActivity CreateBLDeviceActivity(OrganizerRows activityDB)
        {
            switch (activityDB.CAU)
            {
                case DeviceActivityCauses.ReadDiagnostics:
                case DeviceActivityCauses.Installation:
                case DeviceActivityCauses.CommunicationManagement:
                case DeviceActivityCauses.CommunicationTest:
                case DeviceActivityCauses.ValveConfiguration:
                case DeviceActivityCauses.ValveStateManagement:
                case DeviceActivityCauses.ResetCurrentDiagnostics:
                case DeviceActivityCauses.PushData:
                case DeviceActivityCauses.PM1Affiliation:
                case DeviceActivityCauses.FirmwareUpdate:
                case DeviceActivityCauses.DataReadings:
                case DeviceActivityCauses.AdvancedSettings:
                case DeviceActivityCauses.CloneConfiguration:
                case DeviceActivityCauses.BatteryChange:
                case DeviceActivityCauses.CrossCall:
                case DeviceActivityCauses.VolumesAlignment:
                case DeviceActivityCauses.RealTime:
                case DeviceActivityCauses.PostcardSMS:
                case DeviceActivityCauses.ModemDiagnosticsRealTime:
                    return new BLDeviceActivityEx(this, activityDB);

                default:
                    throw new ArgumentException("Invalid cause", activityDB.CAU.ToString());
            }
        }

        public void Reload()
        {
            if (!IsNew)
            {
                Organizer = OrganizerDB.LoadBy(Organizer.IDN, Organizer.IDT);
                BuildActivitiesByDB(OrganizerRowsDB.SearchFor(Organizer.IDN, Organizer.IDT));
            }
        }

        public void Save()
        {
            TransactionHelper.Transactional(inTransaction =>
            {
                OrganizerDB.Save(Organizer);

                foreach (IDeviceActivity activity in _activities)
                {
                    activity.SaveWorkOrder();
                }
            });
        }

        public void Delete()
        {
            TransactionHelper.Transactional(inTransaction =>
            {
                DeleteActivities();
                OrganizerDB.Delete(Organizer.IDN, Organizer.IDT);
            });
        }

        private void DeleteActivities()
        {
            foreach (IDeviceActivity activity in _activities)
            {
                DeviceOperationDB.DeleteByKid(activity.DB.IDT);
                OrganizerRowsDB.Delete(activity.DB.IDN, activity.DB.IDT);
            }
        }
    }
}