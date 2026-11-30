using RETIAMM.Comm.Dlms.Attributes.DlmsBase.General;
using RETIAMM.Comm.Dlms.Attributes.UniTS.General;
using RETIAMM.Contracts.Devices;

namespace RETIAMM.Comm.Dlms
{
    public class DLMSIdentityData
    {
        private IDeviceIdentity _identity;

        public DLMSIdentityData(IDeviceIdentity identity)
        {
            Initialize(identity);
        }

        protected virtual void Initialize(IDeviceIdentity identity)
        {
            _identity = identity;

            DeviceOperationMap operationMap = DLMSOperationMapResolver.DoIt(_identity.Model.Name);

            Ldn = new LdnForUniTSAttribute(null);

            IMFrameCounter = operationMap.CreateFieldIfSupported<IMFrameCounterBaseAttribute>(_identity, DeviceOperationType.FRC_G, ModelParam.IM_FRAME_COUNTER, true);
            MgoFrameCounter = operationMap.CreateFieldIfSupported<MGOfflineFrameCounterBaseAttribute>(_identity, DeviceOperationType.FRC_G, ModelParam.MG_FRAME_COUNTER, true);

            if (_identity.Model.Service != DeviceService.Electric)
            {
                //TODO: va verificato se c'è un field supportato dall'operazione non va verificato il model param che può cambiare!!
                MeteringPointID = operationMap.CreateFieldIfSupported<MeteringPointIDBaseAttribute>(_identity, DeviceOperationType.PDR_G,
               ModelParam.PDR, true);
            }
            else
            {
                //TODO: vedi sopra
                MeteringPointID = operationMap.CreateFieldIfSupported<MeteringPointIDBaseAttribute>(_identity, DeviceOperationType.MPI_G,
              ModelParam.POD, true);
            }

            DeviceID = operationMap.CreateFieldIfSupported<DeviceIDBaseAttribute>(_identity, DeviceOperationType.GDI_G, ModelParam.DEVICE_ID, true);
        }

        public LdnBaseAttribute Ldn { get; private set; }

        public IMFrameCounterBaseAttribute IMFrameCounter { get; private set; }

        public bool IsIMFrameCounterSupported { get { return IMFrameCounter != null; } }

        public MGOfflineFrameCounterBaseAttribute MgoFrameCounter { get; private set; }

        public bool IsMgoFrameCounterSupported { get { return MgoFrameCounter != null; } }

        public MeteringPointIDBaseAttribute MeteringPointID { get; private set; }

        public bool IsMeteringPointIDSupported
        {
            get
            {
                return MeteringPointID != null && _identity.Model.ProtocolVersion != Contracts.Comm.Layers.ProtocolVersions.DLMS_LLSCP_JANZ;
            }
        }

        public DeviceIDBaseAttribute DeviceID { get; private set; }

        public bool IsDeviceIDSupported { get { return DeviceID != null; } }

        public DeviceModelNames ModelName { get { return _identity.Model.Name; } }
    }
}