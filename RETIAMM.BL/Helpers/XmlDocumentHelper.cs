using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;
using System.IO;
using System.Xml;

namespace RETIAMM.BL.Helpers
{
    public static class XmlDocumentHelper
    {
        public static void Serialize<T>(T source, string filePath, string xmlNamespace) where T : class, new()
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            TextWriter txtWriter = new StreamWriter(filePath);
            if (!string.IsNullOrWhiteSpace(xmlNamespace))
            {
                XmlSerializerNamespaces xmlnsEmpty = new XmlSerializerNamespaces();
                xmlnsEmpty.Add("xsi", xmlNamespace);
                xmlSerializer.Serialize(txtWriter, source, xmlnsEmpty);
            }
            else
                xmlSerializer.Serialize(txtWriter, source);

            txtWriter.Close();
        }

        public static string SerializeToXMLString<T>(T XMLObj, bool removeNamespace)
        {
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
            Encoding utf8EncodingWithNoByteOrderMark = new UTF8Encoding(false);

            MemoryStream memStrm = new MemoryStream();
            XmlTextWriter xmlSink = new XmlTextWriter(memStrm, utf8EncodingWithNoByteOrderMark);
            xmlSink.Formatting = Formatting.Indented;

            if (removeNamespace)
            {
                XmlSerializerNamespaces xs = new XmlSerializerNamespaces();
                xs.Add("", "");
                xmlSerializer.Serialize(xmlSink, XMLObj, xs);
            }
            else
                xmlSerializer.Serialize(xmlSink, XMLObj);

            return utf8EncodingWithNoByteOrderMark.GetString(memStrm.ToArray());
        }

        public static T DeserializeFromXMLString<T>(string xmlContent) where T : new()
        {
            T xmlObject = new T();
            XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));

            using (StringReader sr = new StringReader(xmlContent))
            {
                xmlObject = (T)xmlSerializer.Deserialize(sr);
            }
            return xmlObject;
        }

        public static T DeserializeFromXMLFile<T>(string fileName) where T : new()
        {
            if (!File.Exists(fileName))
                throw new FileNotFoundException();

            return DeserializeFromXMLString<T>(File.ReadAllText(fileName));
        }
    }
}
