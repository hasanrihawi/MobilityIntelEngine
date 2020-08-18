using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace com.Service
{
    public class EditionsOverviewService : IEditionsOverviewService
    {
        public ICurrentRequestData currentRequestData { get; }

        public EditionsOverviewService(ICurrentRequestData currentRequestData)
        {
            this.currentRequestData = currentRequestData;
        }

        public async Task<List<EditionOverviewForReturn>> GetByIds(string[] ids)
        {
            return await Task.FromResult(new List<EditionOverviewForReturn> {
            new EditionOverviewForReturn()
            {
                ReferenceId=Guid.NewGuid().ToString(),
                Name="Samsung",
                FullName="Samsung S6 32 GB",
                AveragePrice= 520,
            }});
        }

 
    }
}
