using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xaml;

namespace RETIAMM.MVVM.Helpers
{
    public static class XamlHelper
    {
        public static T CreateInstance<T>(string xamlString) where T : class
        {
            using (TextReader textReader = new StringReader(xamlString))
            {
                XamlSchemaContext xamlSchemaContext = System.Windows.Markup.XamlReader.GetWpfSchemaContext();
                using (XamlXmlReader reader = new XamlXmlReader(textReader, xamlSchemaContext))
                {
                    using (XamlObjectWriter writer = new XamlObjectWriter(reader.SchemaContext))
                    {
                        XamlServices.Transform(reader, writer);
                        return writer.Result as T;
                    }
                }
            }
        }
    }
}
