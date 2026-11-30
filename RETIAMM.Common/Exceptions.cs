using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Text;
using CommResources = RETIAMM.Resources.Comm.Resources;

namespace RETIAMM.Common
{
    [Serializable]
    public class NoDeviceDetectedException : Exception
    {
        public NoDeviceDetectedException() : base(CommResources.NoDeviceDetected) { }

        public NoDeviceDetectedException(Exception innerException) : base(CommResources.NoDeviceDetected, innerException) { }

        public NoDeviceDetectedException(string message) : base(message) { }

        public NoDeviceDetectedException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected NoDeviceDetectedException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class DeviceComPortIOException : Exception
    {
        public DeviceComPortIOException() : base() { }

        public DeviceComPortIOException(string message) : base(message) { }

        public DeviceComPortIOException(string message, Exception innerException) : base(message, innerException) { }

        public DeviceComPortIOException(Exception innerException, string portName) : base(string.Format(CommResources.UnableToCommunicateThroughCOMPortMask, portName), innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected DeviceComPortIOException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class BluetoothComPortIOException : Exception
    {
        public BluetoothComPortIOException() : base() { }

        public BluetoothComPortIOException(string message) : base(message) { }

        public BluetoothComPortIOException(string message, Exception innerException) : base(message, innerException) { }

        public BluetoothComPortIOException(Exception innerException, string portName) : base(string.Format(CommResources.UnableToCommunicateThroughBluetoothCOMPortMask, portName), innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected BluetoothComPortIOException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class UnableToWriteDeviceWhenNotCorrectlyReadException : Exception
    {
        public UnableToWriteDeviceWhenNotCorrectlyReadException()
            : base(CommResources.UnableToWriteDeviceWhenItWasNotCorrectlyRead) { }

        public UnableToWriteDeviceWhenNotCorrectlyReadException(string message)
            : base(message) { }

        public UnableToWriteDeviceWhenNotCorrectlyReadException(string message, Exception innerException)
            : base(message, innerException) { }

        public UnableToWriteDeviceWhenNotCorrectlyReadException(Exception innerException)
            : base(CommResources.UnableToWriteDeviceWhenItWasNotCorrectlyRead, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected UnableToWriteDeviceWhenNotCorrectlyReadException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }

    [Serializable]
    public class DeviceAuthenticationFailException : Exception
    {
        public DeviceAuthenticationFailException() : base(CommResources.DeviceAuthenticationFailed) { }

        public DeviceAuthenticationFailException(Exception innerException) : base(CommResources.DeviceAuthenticationFailed, innerException) { }

        public DeviceAuthenticationFailException(string message) : base(message) { }

        public DeviceAuthenticationFailException(string message, Exception innerException) : base(message, innerException) { }

        [SecurityPermission(SecurityAction.Demand, SerializationFormatter = true)]
        protected DeviceAuthenticationFailException(SerializationInfo info, StreamingContext context)
            : base(info, context)
        {
        }
    }
}