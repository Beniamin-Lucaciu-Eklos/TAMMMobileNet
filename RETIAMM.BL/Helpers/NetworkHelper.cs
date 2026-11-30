using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;

namespace RETIAMM.BL.Helpers
{
    public static class NetworkHelper
    {
        public static bool IsInternetAvailable()
        {
            const int timeoutMsecs = 3000;
            string host = "www.google.com";

            using (Ping ping = new Ping())
            {
                try
                {
                    PingReply reply = ping.Send(host, timeoutMsecs);
                    if (reply.Status == IPStatus.Success)
                        return true;
                }
                catch
                {
                    //intentionally empty
                }
            }
            return false;
        }
    }
}
