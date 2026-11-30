using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Globalization;
using RETIAMM.Common.IValue;

namespace RETIAMM.Tools
{
    public class Logger
    {
        private StringBuilder _sb;
        private string _title;
        private string _header;
        private ValueInfo<string> _logResult;
        private const string ContentSeparator = "------------------------------------";

        public Logger(string title, ValueInfo<string> logResult)
        {
            _title = title;
            _logResult = logResult;
            _sb = new StringBuilder();
            BuildHeader();
        }

        public Logger SetError(Exception ex)
        {
            _sb.Clear();
            _sb.AppendFormat("ERROR: {0}", ex.Message);
            return this;
        }

        public Logger AppendSeparatorLine()
        {
            _sb.AppendLine(ContentSeparator);
            return this;
        }

        public Logger AppendFormatLine(string format, params object[] args)
        {
            _sb.AppendFormat(format, args);
            _sb.AppendLine();
            return this;
        }

        public Logger AppendLine(string value)
        {
            _sb.AppendLine(value);
            return this;
        }

        public void Flush()
        {
            StringBuilder sbFinal = new StringBuilder();

            sbFinal.AppendLine(_header);
            sbFinal.Append(GetContent());

            _logResult.SetValue(sbFinal.ToString());
        }

        public void FlushComplete()
        {
            StringBuilder sbFinal = new StringBuilder();

            sbFinal.AppendLine(_header);
            sbFinal.Append(GetContent());
            sbFinal.AppendLine(GetFooter());

            _logResult.SetValue(sbFinal.ToString());
        }

        private void BuildHeader()
        {
            _header = string.Format(CultureInfo.InvariantCulture, "----> {0:yyyy-MM-dd hh:mm:ss} - START {1}", DateTime.Now, _title);
        }

        private string GetFooter()
        {
            return string.Format(CultureInfo.InvariantCulture, "----> {0:yyyy-MM-dd hh:mm:ss} - END {1}", DateTime.Now, _title);
        }

        private string GetContent()
        {
            string content = _sb.ToString();
            if (!content.EndsWith("\r\n"))
                content += "\r\n";
            return content;
        }
    }
}