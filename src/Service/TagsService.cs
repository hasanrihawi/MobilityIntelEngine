using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using Microsoft.Extensions.Caching.Memory;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace com.Service
{
    /// <summary>
    /// Tags are suggested topics (like Brands, categories and produacts name)
    /// which are cached in memory
    /// </summary>
    public class TagsService : ITagsService
    {
        protected readonly ICurrentRequestData currentRequestData;
        protected readonly IUnitOfWork unitOfWork;
        protected readonly IMapper mapper;
        private readonly IMemoryCache memoryCache;
        public TagsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache memoryCache)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.memoryCache = memoryCache;
        }

        public async Task<List<string>> GetByTagName(string tagName)
        {
            List<string> cachedTags = memoryCache.GetOrCreate("tags", entry =>
          {
              entry.SetAbsoluteExpiration(TimeSpan.FromHours(1));

              var brandsResult = unitOfWork.Repository<Brand>().SearchAsync(new SearchCriteriaSpec<Brand>()).GetAwaiter().GetResult();
              var categorysResult = unitOfWork.Repository<Category>().SearchAsync(new SearchCriteriaSpec<Category>()).GetAwaiter().GetResult();
              var productsResult = unitOfWork.Repository<Product>().SearchAsync(new SearchCriteriaSpec<Product>()).GetAwaiter().GetResult();

              var tagsResult = new List<string>();
              tagsResult.AddRange(brandsResult.Result.Select(x => x.Name));
              tagsResult.AddRange(categorysResult.Result.Select(x => x.Name));
              tagsResult.AddRange(productsResult.Result.Select(x => x.Name));

              return tagsResult;
          });
            List<string> tagsForReturn;
            if (!string.IsNullOrWhiteSpace(tagName))
                tagsForReturn = cachedTags.Where(c => c.ToLower().StartsWith(tagName?.ToLower())).Take(6).ToList();
            else
                tagsForReturn = cachedTags.Take(6).ToList();
            return tagsForReturn;
        }
    }
}