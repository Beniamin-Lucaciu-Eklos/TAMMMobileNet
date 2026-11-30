using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RETIAMM.Common.Events
{
    public interface IMediator
    {
        void Register(object view);
        void Unregister(object view);
        bool NotifyColleagues<T>(string key, T message);
        bool NotifyColleagues<T>(T message);
        void NotifyColleaguesAsync<T>(string key, T message);
        void NotifyColleaguesAsync<T>(T message);
    }
}
