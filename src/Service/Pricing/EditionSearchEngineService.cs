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

        public EditionSearchEngineService(IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache memoryCache)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<EditionSearchForReturn> Search(string name)
        {
            var search = await createSearchModel(name);
            var editions = await getAllEditions(search);
            var categories = await getAllCategories();
            var category = categories.Where(c => c.Name.Equals(search.CategoryName)).FirstOrDefault();

            foreach (var attribute in category.Attributes.Where(c => c.IsEditionAttribute))
            {
                var value = attribute.Values.Where(c => search.Name.Contains(c)).OrderByDescending(c => c).FirstOrDefault();

                if (!string.IsNullOrEmpty(value))
                    search.Attributes.Add(new SpecificationAttributeForSearch()
                    {
                        AttributeName = attribute.Name,
                        AttributeValue = value
                    });
            }

            editions = filter(search, editions);

            Dictionary<EditionForReturn, int> sortedList = new Dictionary<EditionForReturn, int>();

            foreach (var specification in editions)
            {
                var score = Fastenshtein.Levenshtein.Distance(specification.Name, search.Name);
                sortedList.Add(specification, score);
            }

            //if (sortedList.Any())
            //{
            //    var final = sortedList.OrderByDescending(c => c.Value).FirstOrDefault();
            //    return final.Key;
            //}
            //else
            //    return null;

            return new EditionSearchForReturn();

        }

        private static List<EditionForReturn> filter(SpecificationSearch search, List<EditionForReturn> editions)
        {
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

            if (search.Attributes.Any())
            {
                foreach (var attribute in search.Attributes)
                {
                    editions = editions.Where(c =>
                            c.Attributes.Any(a => a.AttributeName.Equals(attribute.AttributeName, StringComparison.InvariantCultureIgnoreCase) &&
                                                  a.AttributeValue.Equals(attribute.AttributeValue, StringComparison.InvariantCultureIgnoreCase))).ToList();
                }
            }

            return editions;
        }

        private async Task<SpecificationSearch> createSearchModel(string name)
        {
            SpecificationSearch search = new SpecificationSearch();
            search.Name = name;

            var editions = await getAllEditions(search);
            var categories = await getAllCategories();

            var productName = editions
                                     .Select(d => d.ProductName)
                                     .Distinct()
                                     .Where(c => search.Name.Contains(c, StringComparison.InvariantCultureIgnoreCase))
                                     .OrderByDescending(c => c.Length)
                                     .FirstOrDefault();

            search.ProductName = productName;

            if (!string.IsNullOrEmpty(search.ProductName))
            {
                search.CategoryName = editions.Where(c => c.ProductName == productName).FirstOrDefault().CategoryName;
                search.BrandName = editions.Where(c => c.ProductName == productName).FirstOrDefault().BrandName;
            }
            return search;
        }

        private async Task<List<EditionForReturn>> getAllEditions(SpecificationSearch search)
        {
            var spec = new SearchCriteriaSpec<Edition>();
            spec.AddInclude("Attributes");
            spec.AddInclude("Attributes.AttributeName");
            spec.AddInclude("Attributes.AttributeValue");
            spec.AddInclude("Product");
            spec.AddInclude("Product.Category");
            spec.AddInclude("Product.Brand");

            var repositoryResult = await unitOfWork.Repository<Edition>().SearchAsync(spec);

            var specList = mapper.Map<SearchResult<EditionForReturn>>(repositoryResult).Result;
            return specList;
        }

        private async Task<List<CategoryForReturn>> getAllCategories()
        {
            var spec = new SearchCriteriaSpec<Category>();
            spec.AddInclude("CategoryAttributes");
            spec.AddInclude("CategoryAttributes.AttributeName");
            spec.AddInclude("CategoryAttributes.AttributeName.AttributeValues");

            var repositoryResult = await unitOfWork.Repository<Category>().SearchAsync(spec);

            var returns = mapper.Map<SearchResult<CategoryForReturn>>(repositoryResult).Result;
            return returns;
        }
    }
}
