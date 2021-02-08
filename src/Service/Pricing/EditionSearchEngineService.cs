using AutoMapper;
using com.API.Models;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.Service.Pricing
{
    public class EditionSearchEngineService : IEditionSearchEngineService
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly IMemoryCache memoryCache;

        public EditionSearchEngineService(IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache memoryCache)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.memoryCache = memoryCache;
        }

        public async Task<EditionSearchForReturn> Search(EditionSearchCriteria search)
        {
            var result = new EditionSearchForReturn() { ProvidedName = search.ProvidedName, ProvidedAttributes = search.MatchedAttributes };

            search = await createSearchModel(search);
            var editions = await applyFilter(search);

            if (!editions.Any())
            {
                result.Confidence = EditionSearchConfidence.Bad;
                result.MatchedEditions = editions;
            }
            else if (search.IsProductNameMatched() && search.Confidence == 100)
            {
                result.Confidence = EditionSearchConfidence.Excellent;
                result.MatchedEditions = editions;
            }
            else if (search.IsProductNameMatched() && search.Confidence >= 50)
            {
                result.Confidence = EditionSearchConfidence.Good;
                result.MatchedEditions = editions;
            }
            else if (search.IsProductNameMatched() && search.Confidence < 100 && search.Confidence < 50)
            {
                result.Confidence = EditionSearchConfidence.Bad;
                result.MatchedEditions = editions;
            }
            else
            {
                Dictionary<EditionForReturn, int> sortedList = new Dictionary<EditionForReturn, int>();
                var normalizedName = normalizeStr(search.ProvidedName);

                foreach (var edition in editions)
                {
                    var score = Fastenshtein.Levenshtein.Distance(normalizeStr(edition.Name), normalizedName);
                    sortedList.Add(edition, score);
                }

                if (sortedList.Any())
                {
                    result.Confidence = EditionSearchConfidence.Bad;
                    var sorted = sortedList.OrderBy(c => c.Value).Take(5).Select(c => c.Key).ToList();
                    result.MatchedEditions.AddRange(sorted);
                }
            }

            return result;

        }

        private async Task<List<EditionForReturn>> applyFilter(EditionSearchCriteria search)
        {
            var editions = await getAllEditions();

            if (!string.IsNullOrEmpty(search.BrandName))
            {
                editions = editions.Where(c => c.BrandName.Equals(search.BrandName, StringComparison.InvariantCultureIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(search.CategoryName))
            {
                editions = editions.Where(c => c.CategoryName.Equals(search.CategoryName, StringComparison.InvariantCultureIgnoreCase)).ToList();
            }

            if (!string.IsNullOrEmpty(search.ProductName))
            {
                editions = editions.Where(c => c.ProductName.Equals(search.ProductName, StringComparison.InvariantCultureIgnoreCase)).ToList();
            }

            if (search.MatchedAttributes.Any())
            {
                foreach (var attribute in search.MatchedAttributes)
                {
                    editions = editions.Where(c =>
                            c.Attributes.Any(a => a.AttributeName.Equals(attribute.AttributeName, StringComparison.InvariantCultureIgnoreCase) &&
                                                  a.AttributeValue.Equals(attribute.AttributeValue, StringComparison.InvariantCultureIgnoreCase))).ToList();
                }
            }

            return editions;
        }

        private async Task<EditionSearchCriteria> createSearchModel(EditionSearchCriteria search)
        {
            var editions = await getAllEditions();
            var categories = await getAllCategories();

            search.ProductName = editions
                                     .Select(d => d.ProductName)
                                     .Where(d => d.Length > 3)
                                     .Distinct()
                                     .Where(c => search.ProvidedName.Replace(" ", "").Contains(c.Replace(" ", ""), StringComparison.InvariantCultureIgnoreCase))
                                     .OrderByDescending(c => c.Length)
                                     .FirstOrDefault();



            if (!string.IsNullOrEmpty(search.ProductName))
            {
                if (string.IsNullOrEmpty(search.CategoryName))
                    search.CategoryName = editions.Where(c => c.ProductName == search.ProductName).FirstOrDefault().CategoryName;

                if (string.IsNullOrEmpty(search.BrandName))
                    search.BrandName = editions.Where(c => c.ProductName == search.ProductName).FirstOrDefault().BrandName;
            }

            if (!string.IsNullOrEmpty(search.CategoryName))
            {
                var category = categories.Where(c => c.Name.Equals(search.CategoryName)).FirstOrDefault();
                search.CategoryAttributes = category.Attributes.Where(c => c.IsEditionAttribute).ToList();

                if (!search.MatchedAttributes.Any())
                    foreach (var attribute in category.Attributes.Where(c => c.IsEditionAttribute))
                    {
                        var normalizedProvidedName = normalizeStr(search.ProvidedName);

                        var value = attribute.Values.Where(c => isMatchAttributeValue(c, normalizedProvidedName)).OrderByDescending(c => c.Length).FirstOrDefault();

                        if (!string.IsNullOrEmpty(value))
                            search.MatchedAttributes.Add(new EditionAttributeForSearch()
                            {
                                AttributeName = attribute.Name,
                                AttributeValue = value
                            });
                    }
            }

            return search;
        }

        private bool isMatchAttributeValue(string attValue, string normalizedProvidedName)
        {
            return normalizeAttributeValue(attValue).Any(c => normalizedProvidedName.Contains(c));
        }

        private async Task<List<EditionForReturn>> getAllEditions()
        {
            List<EditionForReturn> returns = await memoryCache.GetOrCreate("EditionSearchEngine_AllEdition", async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromHours(1));

                var spec = new SearchCriteriaSpec<Edition>();
                spec.AddInclude("Attributes");
                spec.AddInclude("Attributes.AttributeName");
                spec.AddInclude("Attributes.AttributeValue");
                spec.AddInclude("Product");
                spec.AddInclude("Product.Category");
                spec.AddInclude("Product.Brand");

                spec.AddCriteria(c => c.CurrentAverage > 0);

                var repositoryResult = await unitOfWork.Repository<Edition>().SearchAsync(spec);
                return mapper.Map<SearchResult<EditionForReturn>>(repositoryResult).Result;

            });

            return returns;
        }

        private string normalizeStr(string str)
        {
            return str
                    .Replace(" ", "")
                    .Replace("-", "")
                    .Replace("(", "")
                    .Replace(")", "")
                    .Replace("'", "")
                    .Replace("+", "")
                    .Replace(":", "")
                    .ToLower();
        }

        private string[] normalizeAttributeValue(string str)
        {
            switch (str)
            {
                case "Wi-Fi + Cellular":
                    return new string[] { "cellular", "gsm" };
                default:
                    return new string[] { normalizeStr(str) };
            }
        }

        private async Task<List<CategoryForReturn>> getAllCategories()
        {
            List<CategoryForReturn> returns = await memoryCache.GetOrCreate("EditionSearchEngine_AllCategory", async entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromHours(2));

                var spec = new SearchCriteriaSpec<Category>();
                spec.AddInclude("CategoryAttributes");
                spec.AddInclude("CategoryAttributes.AttributeName");
                spec.AddInclude("CategoryAttributes.AttributeName.AttributeValues");

                var repositoryResult = await unitOfWork.Repository<Category>().SearchAsync(spec);
                return mapper.Map<SearchResult<CategoryForReturn>>(repositoryResult).Result;
            });

            return returns;
        }
    }
}
