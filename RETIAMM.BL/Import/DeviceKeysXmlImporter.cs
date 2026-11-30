using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml;
using RETIAMM.Common.Extensions;
using RETIAMM.Common;
using RETIAMM.Contracts.Security;
using RETIAMM.Common.Security;

namespace RETIAMM.BL.Import
{
    public abstract class DeviceKeysXmlImporter : XmlImporter
    {
        private const string DefaultNamespaceUri = null;

        public DeviceKeysXmlImporter(string xmlPathFileName, IDeviceKeys keys)
            : base(xmlPathFileName, null, true)
        {
            Keys = keys;
        }

        protected override string NamespaceUri { get { return DefaultNamespaceUri; } }

        public IDeviceKeys Keys { get; private set; }

        protected bool IsSecured { get; private set; }

        public override void DoIt()
        {
            try
            {
                IsSecured = GetSecuredNodeValue(Document.DocumentElement);
                ParseKeys(Document.DocumentElement);
            }
            catch (ImportException ex)
            {
                TULogger.WriteError(ex);
                throw;
            }
            catch (Exception ex)
            {
                TULogger.WriteError(ex);
                throw new ImportContentException(ex);
            }
        }

        private bool GetSecuredNodeValue(XmlNode nodeKeys)
        {
            return IsChildNodeValueAnActiveFlag(nodeKeys, "secured") ?? false;
        }

        protected abstract void ParseKeys(XmlNode nodeKeys);

        protected string DecodeValue(string value)
        {
            if (IsSecured && !value.IsNullOrEmpty())
                value = SecurityHelper.DecryptString(value);

            return value;
        }
    }

    internal class DeviceKeysXmlImporterV1 : DeviceKeysXmlImporter
    {
        public DeviceKeysXmlImporterV1(string xmlPathFileName)
            : base(xmlPathFileName, DeviceKeys.Create(DeviceKeysOrigin.Imported))
        {
        }

        protected override void ParseKeys(XmlNode nodeKeys)
        {
            if (ExistsNode(nodeKeys, "keyT"))
            {
                Keys.KEYT = DecodeValue(GetChildNodeTextOrNull(nodeKeys, "keyT")).ToHexIfNeeded();
            }

            if (ExistsNode(nodeKeys, "keyC"))
            {
                Keys.KEYC = DecodeValue(GetChildNodeTextOrNull(nodeKeys, "keyC")).ToHexIfNeeded();
            }

            if (ExistsNode(nodeKeys, "usn0"))
            {
                Keys.USN0 = DecodeValue(GetChildNodeTextOrNull(nodeKeys, "usn0"));
            }

            if (ExistsNode(nodeKeys, "pwd0"))
            {
                string textPWD = DecodeValue(GetChildNodeTextOrNull(nodeKeys, "pwd0"));
                if (!textPWD.IsNullOrEmpty())
                    Keys.PWD0 = Encoding.ASCII.GetBytes(textPWD);
            }

            if (ExistsNode(nodeKeys, "usn1"))
            {
                Keys.USN1 = DecodeValue(GetChildNodeTextOrNull(nodeKeys, "usn1"));
            }

            if (ExistsNode(nodeKeys, "pwd1"))
            {
                Keys.PWD1 = DecodeValue(GetChildNodeTextOrNull(nodeKeys, "pwd1"));
            }
        }
    }

    internal class DeviceKeysXmlImporterV2 : DeviceKeysXmlImporterV1
    {
        public DeviceKeysXmlImporterV2(string xmlPathFileName)
            : base(xmlPathFileName)
        {
        }
    }
}