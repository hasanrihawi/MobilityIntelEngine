using com.API.Models;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;
using LumenWorks.Framework.IO.Csv;
using System.Linq;
using System;
using com.Shared.Core;

namespace com.Service
{
    public class PricingService : IPricingService
    {
        private readonly IEditionSearchEngineService editionSearchEngineService;

        public PricingService(IEditionSearchEngineService editionSearchEngineService)
        {
            this.editionSearchEngineService = editionSearchEngineService;
        }

        public Task<List<EditionSearchForReturn>> GetEditionPricies(Microsoft.AspNetCore.Http.IFormFile file)
        {
            var productsCriterias = new List<EditionSearchCriteria>();

            using (var csv = new CachedCsvReader(new StreamReader(file.OpenReadStream()), true))
            {
                try
                {
                    csv.ReadToEnd();
                }
                catch (Exception)
                {
                    throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.InvalidCSV);
                }
                for (int i = 0; i < csv.Records.Count; i++)
                {
                    var productCriteria = new EditionSearchCriteria
                    {
                        ProvidedName = csv.Records[i][0],
                        CategoryName = csv.Records[i][1],
                        BrandName = csv.Records[i][2]
                    };
                    for (int j = 3; j < csv.Records[i].Length; j++)
                    {
                        var value = csv.Records[i][j];
                        if (!string.IsNullOrWhiteSpace(value))
                            productCriteria.MatchedAttributes.Add(new EditionAttributeForSearch()
                            {
                                AttributeName = csv.Columns[j].Name,
                                AttributeValue = value
                            });
                    }
                    productsCriterias.Add(productCriteria);
                }
            }

            editionSearchEngineService.Search(new EditionSearchCriteria() { ProvidedName = "test" }).GetAwaiter().GetResult();

            ConcurrentBag<EditionSearchForReturn> results = new ConcurrentBag<EditionSearchForReturn>();
            Parallel.ForEach(productsCriterias, async productCriteria =>
            {
                var res = await editionSearchEngineService.Search(productCriteria);
                results.Add(res);
            });
            var sortedResults = results.ToList().OrderBy(x => x.Confidence).ToList();
            return Task.FromResult(sortedResults);
        }
    }
}