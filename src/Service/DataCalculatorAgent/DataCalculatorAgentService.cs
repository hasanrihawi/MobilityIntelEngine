using com.Service.Interfaces;
using com.Shared.Core.AppSettings;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.DataCalculatorAgent
{
    public class DataCalculatorAgentService : IDataCalculatorAgentService
    {
        public readonly AppSettings appSettings;
        public readonly ILinksService linksService;
        public readonly IRowPricesService rowPricesService;
        public readonly ILinkActivitiesService linkActivitiesService;

        public DataCalculatorAgentService(IOptions<AppSettings> options,
            IRowPricesService rowPricesService,
            ILinksService linksService,
            ILinkActivitiesService linkActivitiesService)
        {
            this.appSettings = options.Value;
            this.linksService = linksService;
            this.rowPricesService = rowPricesService;
            this.linkActivitiesService = linkActivitiesService;
        }

        public Task<DataCalculatorAgentResult> Process()
        {
            throw new NotImplementedException();
        }
    }
}
