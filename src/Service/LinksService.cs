using AutoMapper;
using com.API.Models;
using com.API.Models.ReturnModel;
using com.API.Models.SearchModel;
using com.Service.Interfaces;
using com.Service.Properties;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using Service.DataAccess.Specifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class LinksService : BaseService<Link>, ILinksService
    {
        private readonly IMemoryCache memoryCache;
        private readonly IMailer mailer;
        private readonly DataCollectorAgentSettings _dataCollectorAgentSettings;

        public LinksService(ICurrentRequestData currentRequestData, IUnitOfWork unitOfWork, IMapper mapper, IMemoryCache memoryCache, IMailer mailer, IOptions<AppSettings> appSettings)
            : base(currentRequestData, unitOfWork, mapper)
        {
            this.memoryCache = memoryCache;
            this.mailer = mailer;
            _dataCollectorAgentSettings = appSettings.Value.DataCollectorAgentSettings;
        }

        public async Task<LinkAddedResult> Add(LinkForAdd objFoAdd)
        {
            LinkAddedResult result = new LinkAddedResult();
            var spec = new SearchCriteriaSpec<Provider>();
            List<Provider> cachedProviders = memoryCache.GetOrCreate("providers", entry =>
            {
                entry.SetAbsoluteExpiration(TimeSpan.FromMinutes(10));
                return unitOfWork.Repository<Provider>().SearchAsync(spec).GetAwaiter().GetResult().Result;
            });

            var specification = await unitOfWork.Repository<Specification>().SingleOrDefaultAsync(x => x.ReferenceId == objFoAdd.SpecificationReferenceId);
            if (specification == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            foreach (var url in objFoAdd.Urls)
            {
                if (string.IsNullOrWhiteSpace(url))
                    continue;

                bool isValidUrl = Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                    && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
                if (!isValidUrl)
                {
                    result.InvalidUrl.Add(url);
                    continue;
                }

                var currentProvider = cachedProviders.Where(p => uriResult.Host.ToLower().Contains(p.Name.ToLower())).FirstOrDefault();
                if (currentProvider == null)
                {
                    result.InvalidUrl.Add(url);
                    continue;
                }

                var alreadyAdded = await unitOfWork.Repository<Link>().FirstOrDefaultAsync(c => c.URL.ToLower() == url.ToLower() && c.IsDeleted == false);
                if (alreadyAdded != null)
                {
                    result.AlreadyLinkExisted.Add(mapper.Map<LinkForReturn>(alreadyAdded));
                    continue;
                }

                var entity = mapper.Map<Link>(objFoAdd);
                entity.Specification = specification;
                entity.ProviderId = currentProvider.Id;
                entity.URL = url;
                var addedLink = await unitOfWork.Repository<Link>().AddAsync(entity);

                result.NewLinkAdded.Add(mapper.Map<LinkForReturn>(addedLink));
            }
            await unitOfWork.CompleteAsync();

            return result;
        }

        public override async Task<SearchResult<TReturn>> Find<TReturn>(SearchCriteria searchCriteria = null)
        {
            var spec = new SearchCriteriaSpec<Link>();
            spec.AddInclude(x => x.Specification.Edition.Product.Category);
            spec.AddInclude(x => x.Specification.Edition.Product.Brand);
            spec.AddInclude(x => x.Provider);
            spec.AddInclude(x => x.CreatedBy);
            if (searchCriteria?.SpecificationReferenceId != null)
                spec.AddCriteria(x => x.Specification.ReferenceId == searchCriteria.SpecificationReferenceId);
            else
                spec.ApplyPaging(searchCriteria.Skip, searchCriteria.Take);

            if (searchCriteria?.LinkActivityStatusEnum != null && searchCriteria.LinkActivityStatusEnum.HasValue)
                spec.AddCriteria(x => x.LastStatus == (LinkActivityStatus)searchCriteria.LinkActivityStatusEnum.Value);

            if (searchCriteria?.UserName != null)
                spec.AddCriteria(x => x.CreatedBy.FullName == searchCriteria.UserName);

            if (searchCriteria?.ProviderName != null)
                spec.AddCriteria(x => x.Provider.Name == searchCriteria.ProviderName);

            if (searchCriteria?.ProductName != null)
                spec.AddCriteria(x => x.Specification.Edition.Product.Name == searchCriteria.ProductName);

            if (searchCriteria.BrandNames?.FirstOrDefault() != null)
                spec.AddCriteria(x => x.Specification.Edition.Product.Brand.Name == searchCriteria.BrandNames.First());

            if (searchCriteria.CategoryNames?.FirstOrDefault() != null)
                spec.AddCriteria(x => x.Specification.Edition.Product.Category.Name == searchCriteria.CategoryNames.First());

            applySorting(searchCriteria, spec);

            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);
            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<Link> BookingLink<TReturn>(TReturn objForUpdate)
        {
            try
            {
                var updatedEntity = mapper.Map<Link>(objForUpdate);
                var originalEntity = await unitOfWork.Repository<Link>().GetByReferenceIdAsync(updatedEntity.ReferenceId);
                var finalEntity = mapper.Map(objForUpdate, originalEntity);
                var result = await unitOfWork.Repository<Link>().UpdateAsync(finalEntity);
                await unitOfWork.CompleteAsync();

                return result;
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return null;
            }
        }

        public async Task SetNextTime<TReturn>(TReturn objForUpdate)
        {
            try
            {
                var updatedEntity = mapper.Map<Link>(objForUpdate);

                var originalEntity = await unitOfWork.Repository<Link>().GetByReferenceIdAsync(updatedEntity.ReferenceId, false);
                originalEntity.NextTime = updatedEntity.NextTime;
                originalEntity.LastCall = updatedEntity.LastCall;
                originalEntity.LastActivityDescription = updatedEntity.LastActivityDescription;
                originalEntity.LastStatus = updatedEntity.LastStatus;

                await unitOfWork.Repository<Link>().PatchAsync(originalEntity,
                                                                p => p.NextTime,
                                                                p => p.LastCall,
                                                                p => p.LastStatus,
                                                                p => p.LastActivityDescription);

                //await unitOfWork.CompleteAsync();
            }
            catch (DbUpdateConcurrencyException ex)
            {
                return;
            }
        }

        public async Task<SearchResult<TReturn>> GetReadyToProcess<TReturn>(AppSettings appSettings)
        {
            var spec = new SearchCriteriaSpec<Link>();

            var skipping = new Random().Next(0, 8);

            spec.AddCriteria(o => o.NextTime <= DateTime.UtcNow);
            spec.AddCriteria(o => o.IsActive);
            spec.ApplyPaging(0, 1);
            spec.ApplyOrderBy(o => o.NextTime);

            spec.AddInclude(c => c.Provider.Templates);


            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);

            return mapper.Map<SearchResult<TReturn>>(result);
        }

        public async Task<TReturn> GetLinkByRefId<TReturn>(Guid id)
        {
            var spec = new SearchCriteriaSpec<Link>();
            spec.AddCriteria(o => o.ReferenceId == id);
            spec.AddInclude(c => c.Provider.Templates);
            spec.AddInclude(c => c.Specification);

            var result = await unitOfWork.Repository<Link>().SearchAsync(spec);

            if (result.TotalCount == 0)
                return default;

            return mapper.Map<TReturn>(result.Result.FirstOrDefault());
        }

        public async Task<List<LinkForAgent>> BookLinks(int[] excludedProviderId)
        {
            var links = await unitOfWork.ReadRepository().BookLinks(_dataCollectorAgentSettings.TimeOutByMinutes, _dataCollectorAgentSettings.Page, excludedProviderId);

            if (links.Any())
            {
                var bookSessionId = links.First().BookSessionId;

                var spec = new SearchCriteriaSpec<Link>();
                spec.AddCriteria(o => o.BookSessionId == bookSessionId);
                spec.AddInclude(c => c.Specification);

                var result = await unitOfWork.Repository<Link>().SearchAsync(spec);

                return mapper.Map<List<LinkForAgent>>(result.Result);
            }

            return mapper.Map<List<LinkForAgent>>(links);
        }

        public async Task<LinkForReturn> ReportLink(Guid linkReferenceId)
        {
            var itemToUpdate = await unitOfWork.Repository<Link>().GetByReferenceIdAsync(linkReferenceId);
            itemToUpdate.IsReported = true;
            itemToUpdate.ReportDate = DateTime.UtcNow;
            var result = await unitOfWork.Repository<Link>().UpdateAsync(itemToUpdate);
            var emailBody = Resources.reportedLinksTemplate;
            emailBody = emailBody.Replace("##URL##", itemToUpdate.URL);
            emailBody = emailBody.Replace("##LinkReferenceId##", itemToUpdate.ReferenceId.ToString());
            emailBody = emailBody.Replace("##SpecificationReferenceId##", itemToUpdate.Specification.ReferenceId.ToString());
            emailBody = emailBody.Replace("##SpecificationName##", itemToUpdate.Specification.Name);
            //emailBody = emailBody.Replace("##CreatedBy##", itemToUpdate.CreatedBy.UserName);
            await mailer.SendEmailAsync(itemToUpdate.CreatedBy.Email, $"Reported Link: {itemToUpdate.URL.Substring(0, 80)} ...", emailBody);
            await unitOfWork.CompleteAsync();
            return mapper.Map<LinkForReturn>(result);
        }

        public async Task<int> FailedLinksCount(int duration)
        {
            var value = await unitOfWork.ReadRepository().FailedLinksCount(duration);
            return value;
        }

        public async Task<int> FailedLinksDeactivate(int duration)
        {
            var value = await unitOfWork.ReadRepository().FailedLinksDeactivate(duration);
            return value;
        }

        private void applySorting(SearchCriteria searchCriteria, SearchCriteriaSpec<Link> spec)
        {
            switch (searchCriteria.OrderByCriteria?.Keyword)
            {
                case KeywordEnum.CreatedDate:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.CreatedDate);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.CreatedDate);
                            break;
                    }
                    break;
                case KeywordEnum.SpecificationName:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.Specification.Name);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.Specification.Name);
                            break;
                    }
                    break;
                case KeywordEnum.ProductName:
                    switch (searchCriteria.OrderByCriteria.SortType)
                    {
                        case SortTypeEnum.DESC:
                            spec.ApplyOrderByDescending(x => x.Specification.Edition.Product.Name);
                            break;
                        case SortTypeEnum.ASC:
                        default:
                            spec.ApplyOrderBy(x => x.Specification.Edition.Product.Name);
                            break;
                    }
                    break;
                case KeywordEnum.None:
                default:
                    break;
            }
        }

        public async Task<List<LinksStatusForReturn>> GetLinkStatus(LinksStatusCriteria criteria)
        {
            StringBuilder sb = new StringBuilder();

            if (!string.IsNullOrEmpty(criteria.UserName))
            {
                var user = await unitOfWork.Repository<User>().FirstOrDefaultAsync(c => c.FullName.ToLower() == criteria.UserName.ToLower(), false);
                if (user != null)
                {
                    sb.Append($" AND CreatedById = {user.Id}");
                }
            }

            if (!string.IsNullOrEmpty(criteria.ProviderName))
            {
                var provider = await unitOfWork.Repository<Provider>().SingleOrDefaultAsync(c => c.Name.ToLower() == criteria.ProviderName.ToLower());
                if (provider != null)
                {
                    sb.Append($" AND ProviderId = {provider.Id}");
                }
            }

            var results = await unitOfWork.ReadRepository().GetLinksStatus(sb.ToString());
            return mapper.Map<List<LinksStatusForReturn>>(results);
        }

        public async Task<LinkForReturn> ForceRead(Guid referenceId)
        {
            var entity = await unitOfWork.Repository<Link>().GetByReferenceIdAsync(referenceId);

            if (entity == null)
                throw new DetailedException(StringsConsts.Locations.RequestBody, ErrorCodes.ResourceNotFound);

            entity.ForceRead = true;

            var result = await unitOfWork.Repository<Link>().UpdateAsync(entity);

            await unitOfWork.CompleteAsync();
            return mapper.Map<LinkForReturn>(result);
        }
    }
}