using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RETIAMM.Invoker
{
    class Program
    {
        static void Main(string[] args)
        {
            string pathFileName = Path.Combine(Directory.GetCurrentDirectory(), "RETIAMM.exe");
            string[] arg = { "-usn", "XXX", "-pwd", "YYY", "-idn", "UUU", "-odl", "WWW", "-output", "ZZZ" };
            Process.Start(pathFileName, String.Join(" ", arg));
        }
    }
}
