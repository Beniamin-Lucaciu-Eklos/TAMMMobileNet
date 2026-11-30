using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Input;
using DBEnum;
using RETIAMM.MVVM.Helpers;
using RETIAMM.MVVM.Commands;
using RETIAMM.MVVM.ViewModels;
using RETIAMM.MVVM.Menu;
using RETIAMM.BL.WorkOrder;
using RETIAMM.BL.Helpers;
using RETIAMM.Common.Observable;
using ContractsResources = RETIAMM.Resources.Contracts.ResourcesHelper;
using RETIAMM.Contracts.Devices;
using RETIAMM.Extensions;
using RETIAMM.Common.IValue;
using RETIAMM.Contracts.Comm.Layers;

namespace RETIAMM.Device.Communication
{
    public class ProtocolSelectorViewModel : RETIAMMViewModelBase
    {
        public ProtocolSelectorViewModel()
            : this(null, null)
        {
        }

        public ProtocolSelectorViewModel(RETIAMMViewModelBase parent, string propertyName)
            : base(parent, propertyName, validateAfterUILoaded: false)
        {
            Initialize();
            SetupValidations();
            Bind();
            CreateCommands();
            EnsureMenuItems();
            AcceptChanges();
        }

        protected override void Initialize()
        {
            Protocol = new RETIAMMValueInfo<KVStringPair>(this, "Protocol");
        }

        private void SetupValidations()
        {
            this.AddValidationForFatal(() => Protocol)
             .When(() => Protocol.Value == null);
        }

        protected override void Bind()
        {
            base.Bind();

            IEnumerable<PROTValues> protocols = DBEnum<PROTValues>.GetConstants().Where(x => x != PROTValues.CTR);
            Protocols = new KvpStringObservableCollection(protocols.Select(x => new KVStringPair(DBEnum<PROTValues>.GetDBValue(x), (ContractsResources.GetLocalizedDBDescription(x)))));

            Validate();
        }

        public KvpStringObservableCollection Protocols { get; protected set; }

        public RETIAMMValueInfo<KVStringPair> Protocol { get; protected set; }
    }
}
