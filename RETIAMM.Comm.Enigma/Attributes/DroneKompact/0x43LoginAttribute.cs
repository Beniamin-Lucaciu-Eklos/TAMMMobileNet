using RETIAMM.Comm.Enigma.Types.DroneKompact;
using RETIAMM.Common.Extensions;
using RETIAMM.Contracts.Devices;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Comm.Enigma.Attributes.DroneKompact
{
    public class LoginAttribute : EnigmaFieldBase<LoginStructure>
    {
        public const byte Administrator = 0x08;

        protected static readonly MicroOperationParam SupportedMicroOpeParam = MicroOperationParam.Unassigned;
        protected static readonly ModelParam[] SupportedModelParams = new ModelParam[]
        {
            ModelParam.ENIGMA_DRONE_KOMPACT,
        };
               
        public LoginAttribute()
            : this(null)
        {
        }

        public LoginAttribute(IDevice device)
            : base(0x43, DeviceFieldWriteMode.Exec, device, SupportedMicroOpeParam, SupportedModelParams)
        {
            Value = new LoginStructure();
        }

        public static DeviceFieldInfo CreateInfo()
        {
            return new DeviceFieldInfo(typeof(LoginAttribute), SupportedMicroOpeParam, SupportedModelParams);
        }

        public void SetValue(byte user, byte[] password)
        {
            Value.User = user;
            Value.Password = password;
        }

        public override LoginStructure Value { get; protected set; }
    }
}