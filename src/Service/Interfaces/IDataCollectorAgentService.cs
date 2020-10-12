using com.Service.DataCollectorAgent;
using com.Shared.Core.AppSettings;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Interfaces
{
    public interface IDataCollectorAgentService
    {
        bool CanRunNow();

        Task<DataCollectorAgentResult> Process();

        Task<FetchPriceResult> ProcessLinkByReferenceId(string refId);

        Task<FetchPriceResult> ProcessURL(string url);
    }
}
