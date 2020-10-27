using AutoMapper;
using com.API.Models;
using com.Service.Interfaces;
using com.Shared.Core;
using LinqKit;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace com.Service
{
    public class TagsService : ITagsService
    {
        protected readonly ICurrentRequestData currentRequestData;
        protected readonly IUnitOfWork unitOfWork;
        protected readonly IMapper mapper;

        public TagsService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
        }

        public async Task<List<string>> Find(SearchCriteria searchCriteria = null)
        {
            var brandSpec = new SearchCriteriaSpec<Brand>();
            if (!string.IsNullOrEmpty(searchCriteria?.TagName))
                brandSpec.AddCriteria(c => c.Name.ToLower().StartsWith(searchCriteria.TagName.ToLower()));
            var brandsResult = await unitOfWork.Repository<Brand>().SearchAsync(brandSpec);

            var categorySpec = new SearchCriteriaSpec<Category>();
            if (!string.IsNullOrEmpty(searchCriteria?.TagName))
                categorySpec.AddCriteria(c => c.Name.ToLower().StartsWith(searchCriteria.TagName.ToLower()));
            var categorysResult = await unitOfWork.Repository<Category>().SearchAsync(categorySpec);

            var productSpec = new SearchCriteriaSpec<Product>();
            if (!string.IsNullOrEmpty(searchCriteria?.TagName))
                productSpec.AddCriteria(c => c.Name.ToLower().StartsWith(searchCriteria.TagName.ToLower()));
            var productsResult = await unitOfWork.Repository<Product>().SearchAsync(productSpec);

            List<string> tagsResult = new List<string>();
            tagsResult.AddRange(brandsResult.Result.Select(x => x.Name));
            tagsResult.AddRange(categorysResult.Result.Select(x => x.Name));
            tagsResult.AddRange(productsResult.Result.Select(x => x.Name));

            return tagsResult.Take(6).ToList();
        }

    }
}
