using com.Shared.Core.AppSettings;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IDataCollectorAgentService
    {
        Task<Dictionary<string, int>> Process();
    }
}
