using RETIAMM.Comm.Ctr.HAL.Protocols;
using RETIAMM.Contracts.Devices;
using RETIAMM.Comm.Ctr.HAL.Helpers;
using System.Collections.Generic;
using System;
using RETIAMM.Comm.Ctr.Types;
using System.Linq;

namespace RETIAMM.Comm.Ctr.Methods
{
    public class CTRValveStateDeviceFieldMethod : CtrFieldBase<bool>
    {
        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[] { ModelParam.VALVE_REMOTE_RECONNECT };

        public CTRValveStateDeviceFieldMethod(IDevice device)
            : base(CTRObj.ValveCommand, device, SupportedMicroOpeParam, SupportedModelParams)
        {
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(CTRValveStateDeviceFieldMethod), SupportedMicroOpeParam, SupportedModelParams);
        }

        protected override void OnAcquireValue(object value)
        {
            throw new NotImplementedException();
        }

        public override void SetValue(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            DateTime currTime = DateTime.Now;
            ParametriComandoValvola par = new ParametriComandoValvola();
            par.com = (byte)(this.Value ? 0x55 : 0xAA);
            par.motivo = (byte)(this.Value ? 0x00 : 0x04);
            par.trySwitch = false;
            par.pssw = psswdToBcd("111111");

            par.AA_s = (short)(currTime.Year - 2000);
            par.MM_s = (short)0;
            par.GG_s = (short)0;
            par.hh_s = (short)currTime.Hour;
            par.mm_s = (short)(currTime.Minute + 1);
        }

        public static byte[] psswdToBcd(String passwd)
        {
            int[] array = pswdToIntArray(passwd);
            List<byte> bcd = new List<byte>();
            for (int i = 0; i < array.Length; i += 2)
            {
                bcd.Add((byte)(((array[i] & 0xF) << 4) + (array[i + 1] & 0xF)));
            }
            return bcd.ToArray();
        }

        public static int[] pswdToIntArray(String str)
        {
            int[] digits = new int[6];
            for (int i = 0; i < str.Length; i++)
            {
                digits[i] = (int)char.GetNumericValue(str[i]);
            }
            return digits;
        }

        protected override void OnAcknowledgeWriting(IDeviceValues valuesForReading, IDeviceValues valuesForWriting)
        {
            valuesForReading.CurrentDiagnostics.SetValue(new CurrentDiagnosticsFlags(), ValueException);
        }

        public override bool Value { get; protected set; }

        public override CTRWriteModes WriteMode
        {
            get
            {
                return CTRWriteModes.ExecuteByPreparing;
            }
        }

        public override List<CTRPacket> RetrieveExecPacket()
        {
            return PacketBuilder.BuildExecPackets(Device.Model, null, ObjID);
        }
    }
}