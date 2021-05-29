using AutoMapper;
using com.API.Models;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using FileType = Service.DataAccess.Model.FileType;

namespace com.Service.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<DateTime, DateTime>().ConvertUsing<UtcDateConverter>();

            // Add as many of these lines as you need to map your objects
            CreateMap<Brand, BrandForReturn>();
            CreateMap<BrandForAdd, Brand>();
            CreateMap<BrandForReturn, Brand>();
            CreateMap<SearchResult<Brand>, SearchResult<BrandForReturn>>();

            CreateMap<Category, CategoryForReturn>()
                .ForMember(q => q.Attributes, option => option.MapFrom(q => q.CategoryAttributes))
                ;
            CreateMap<CategoryAttribute, CategoryAttributeForReturn>()
                .ForMember(q => q.Name, option => option.MapFrom(q => q.AttributeName.Name))
                .ForMember(q => q.Values, option => option.MapFrom(q => q.AttributeName.AttributeValues))
                ;
            CreateMap<AttributeValue, string>().ConvertUsing(r => r.Value);

            CreateMap<EditionDaily, EditionDailyItem>()
                .ForMember(q => q.TimeFrame, option => option.MapFrom(q => new DateTimeOffset(q.TimeFrame).ToUniversalTime().ToUnixTimeSeconds()))
                ;

            CreateMap<EditionHourly, EditionHourlyItem>()
                .ForMember(q => q.TimeFrame, option => option.MapFrom(q => new DateTimeOffset(q.TimeFrame).ToUniversalTime().ToUnixTimeSeconds()))
                ;

            CreateMap<CategoryForAdd, Category>();
            CreateMap<CategoryForReturn, Category>();
            CreateMap<SearchResult<Category>, SearchResult<CategoryForReturn>>();

            CreateMap<Product, ProductForReturn>();
            CreateMap<ProductForAdd, Product>();
            CreateMap<ProductForReturn, Product>();
            CreateMap<SearchResult<Product>, SearchResult<ProductForReturn>>();

            CreateMap<Product, ProductWithHealthForReturn>()
                .ForMember(q => q.HealthDetails, option => option.MapFrom(p => getProductHealth(p)))
                ;

            CreateMap<SearchResult<Product>, SearchResult<ProductWithHealthForReturn>>();


            CreateMap<User, UserForReturn>();
            CreateMap<UserForAdd, User>();
            CreateMap<UserForReturn, User>();

            CreateMap<User, UserSummaryForReturn>();

            CreateMap<UserForUpdate, User>();
            CreateMap<User, UserForUpdate>();

            CreateMap<Link, LinkForAgent>();
            CreateMap<LinkForAgent, Link>();
            CreateMap<SearchResult<Link>, SearchResult<LinkForAgent>>();

            CreateMap<ProcessingTemplate, ProcessingTemplateForAgent>();
            CreateMap<ProcessingTemplateForAgent, ProcessingTemplate>();


            CreateMap<Business, BusinessForReturn>();
            CreateMap<BusinessForAdd, Business>();
            CreateMap<BusinessForReturn, Business>();


            CreateMap<RawPrice, RawPriceForReturn>();
            CreateMap<RawPriceForAdd, RawPrice>();
            CreateMap<RawPriceForReturn, RawPrice>();
            CreateMap<SearchResult<RawPrice>, SearchResult<RawPriceForReturn>>();

            CreateMap<Market, MarketForReturn>();
            CreateMap<SearchResult<Market>, SearchResult<MarketForReturn>>();


            CreateMap<LinkActivity, LinkActivityForReturn>();
            CreateMap<LinkActivityForAdd, LinkActivity>();
            CreateMap<LinkActivityForReturn, LinkActivity>();
            CreateMap<SearchResult<LinkActivity>, SearchResult<LinkActivityForReturn>>();

            CreateMap<WatchList, WatchListForReturn>()
            .ForMember(q => q.Editions, option => option.MapFrom(q => q.Editions));

            CreateMap<WatchListEditions, EditionForReturn>()
                .ForMember(q => q.ReferenceId, option => option.MapFrom(q => q.Edition.ReferenceId))
                .ForMember(q => q.Name, option => option.MapFrom(q => q.Edition.Name))
                .ForMember(q => q.Open, option => option.MapFrom(q => q.Edition.Open))
                .ForMember(q => q.Close, option => option.MapFrom(q => q.Edition.Close))
                .ForMember(q => q.Highest, option => option.MapFrom(q => q.Edition.Highest))
                .ForMember(q => q.Lowest, option => option.MapFrom(q => q.Edition.Lowest))
                .ForMember(q => q.CurrentAverage, option => option.MapFrom(q => q.Edition.CurrentAverage))
                .ForMember(q => q.GradeAverage, option => option.MapFrom(q => getGrades(q.Edition.CurrentAverage)))
                .ForMember(q => q.Ratio, option => option.MapFrom(q => q.Edition.Ratio))
                .ForMember(q => q.BrandName, option => option.MapFrom(q => q.Edition.Product.Brand.Name))
                .ForMember(q => q.CategoryName, option => option.MapFrom(q => q.Edition.Product.Category.Name))
                .ForMember(q => q.Attributes, option => option.MapFrom(q => q.Edition.Attributes))
                .ForMember(q => q.ProductName, option => option.MapFrom(q => q.Edition.Product.Name))
                .ForMember(q => q.IsExistInWatchList, option => option.MapFrom(q => true))
                ;


            CreateMap<WatchListForReturn, WatchList>();
            CreateMap<SearchResult<WatchList>, SearchResult<WatchListForReturn>>();

            CreateMap<Edition, EditionForReturn>()
                .ForMember(q => q.BrandName, option => option.MapFrom(q => q.Product.Brand.Name))
                .ForMember(q => q.CategoryName, option => option.MapFrom(q => q.Product.Category.Name))
                .ForMember(q => q.Attributes, option => option.MapFrom(q => q.Attributes))
                .ForMember(q => q.IsExistInWatchList, option => option.MapFrom(q => q.IsExistInWatchList))
                .ForMember(q => q.GradeAverage, option => option.MapFrom(q => getGrades(q.CurrentAverage)))
                ;
            CreateMap<EditionAttribute, EditionAttributeForReturn>()
                .ForMember(q => q.AttributeName, option => option.MapFrom(q => q.AttributeName.Name))
                .ForMember(q => q.AttributeValue, option => option.MapFrom(q => q.AttributeValue.Value))
                ;
            CreateMap<EditionForAdd, Edition>();
            CreateMap<EditionForReturn, Edition>();
            CreateMap<SearchResult<Edition>, SearchResult<EditionForReturn>>();

            CreateMap<WatchList, WatchChartsForReturn>()
                .ForMember(q => q.Editions, option => option.MapFrom(q => q.Editions));
            //.ForMember(q => q.EditionReferenceIds, option => option.MapFrom(q => q.Editions.Select(x => x.Edition.ReferenceId)));
            ;
            CreateMap<WatchListEditions, WatchChartsItem>()
                .ForMember(q => q.EditionReferenceId, option => option.MapFrom(q => q.Edition.ReferenceId))
                .ForMember(q => q.EditionName, option => option.MapFrom(q => q.Edition.Name))
                ;

            CreateMap<SearchResult<WatchList>, SearchResult<WatchChartsForReturn>>();

            CreateMap<SpecificationForAdd, Specification>();
            CreateMap<Specification, SpecificationForReturn>()
                .ForMember(q => q.ProductReferenceId, option => option.MapFrom(q => q.Edition.Product.ReferenceId))
                .ForMember(q => q.EditionReferenceId, option => option.MapFrom(q => q.Edition.ReferenceId))
                .ForMember(q => q.ProductName, option => option.MapFrom(q => q.Edition.Product.Name))
                .ForMember(q => q.BrandName, option => option.MapFrom(q => q.Edition.Product.Brand.Name))
                .ForMember(q => q.CategoryName, option => option.MapFrom(q => q.Edition.Product.Category.Name))
                ;
            CreateMap<SearchResult<Specification>, SearchResult<SpecificationForReturn>>();

            CreateMap<SpecificationAttribute, SpecificationAttributeForReturn>()
                .ForMember(q => q.AttributeName, option => option.MapFrom(q => q.AttributeName.Name))
                .ForMember(q => q.AttributeValue, option => option.MapFrom(q => q.AttributeValue.Value))
                ;
            CreateMap<SpecificationAttributeForAdd, SpecificationAttribute>();

            CreateMap<Provider, ProviderForReturn>();
            CreateMap<SearchResult<Provider>, SearchResult<ProviderForReturn>>();

            CreateMap<LinkForAdd, Link>()
                .ForMember(q => q.URL, option => option.MapFrom(q => q.Urls))
                ;
            CreateMap<Link, LinkForReturn>()
                .ForMember(q => q.ProductName, option => option.MapFrom(q => q.Specification.Edition.Product.Name))
                .ForMember(q => q.BrandName, option => option.MapFrom(q => q.Specification.Edition.Product.Brand.Name))
                .ForMember(q => q.CategoryName, option => option.MapFrom(q => q.Specification.Edition.Product.Category.Name))
                .ForMember(q => q.CreatedBy, option => option.MapFrom(q => q.CreatedBy.FullName))
                ;
            CreateMap<SearchResult<Link>, SearchResult<LinkForReturn>>();

            CreateMap<LinkStatistics, LinkStatisticsForReturn>()
                .ForMember(q => q.Status, option => option.MapFrom(q => q.LastActivityStatus.ToString()))
                .ForMember(q => q.ActivityDayInfo, option => option.MapFrom(q => getActivityInfo(q)))
                ;


            CreateMap<Post, PostForReturn>()
                .ForMember(q => q.CurrentUserReaction, option => option.MapFrom(q => q.Reactions.FirstOrDefault()));

            CreateMap<PostForAdd, Post>()
                .ForMember(q => q.Topics, option => option.Ignore())
                .ForMember(q => q.Mentions, option => option.Ignore())
                ;

            CreateMap<AttachmentForAdd, Attachment>();
            CreateMap<Attachment, AttachmentForReturn>()
                .ForMember(q => q.ThumbUrl, option => option.MapFrom(q => getThumb(q)));
            ;

            CreateMap<PostForReturn, Post>();
            CreateMap<SearchResult<Post>, SearchResult<PostForReturn>>();

            CreateMap<Comment, CommentForReturn>();
            CreateMap<CommentForAdd, Comment>();
            CreateMap<CommentForReturn, Comment>();

            CreateMap<PostTopic, TopicForReturn>()
                .ForMember(q => q.Name, option => option.MapFrom(q => q.Topic.Name))
                .ForMember(q => q.ReferenceId, option => option.MapFrom(q => q.Topic.ReferenceId))
                ;
            //CreateMap<TopicForAdd, PostTopic>()
            //    .ForMember(q => q.Topic, option => option.Ignore())
            //    ;
            CreateMap<TopicForReturn, PostTopic>();
            CreateMap<Topic, TopicForReturn>();
            CreateMap<TopicForReturn, Topic>();
            CreateMap<SearchResult<Topic>, SearchResult<TopicForReturn>>();

            CreateMap<AttendeeInfo, AttendeeInfoForReturn>();
            CreateMap<AttendeeInfoForAdd, AttendeeInfo>();
            CreateMap<SearchResult<AttendeeInfo>, SearchResult<AttendeeInfoForReturn>>();
            CreateMap<AttendeeInfoForReturn, AttendeeInfo>();


            CreateMap<AttributeName, AttributeNamesForReturn>();
            CreateMap<AttributeNamesForReturn, AttributeName>();
            CreateMap<SearchResult<AttributeName>, SearchResult<AttributeNamesForReturn>>();


            CreateMap<AttributeValue, AttributeValuesForReturn>();
            CreateMap<AttributeValuesForReturn, AttributeValue>();
            CreateMap<AttributeValueForAdd, AttributeValue>();
            CreateMap<AttributeValueForRename, AttributeValue>();
            CreateMap<SearchResult<AttributeValue>, SearchResult<AttributeValuesForReturn>>();

            CreateMap<LinksStatus, LinksStatusForReturn>()
                .ForMember(p => p.StatusId, option => option.MapFrom(q => q.Status));

            CreateMap<UserProfileForUpdate, Business>()
                     .ForMember(p => p.Name, option => option.MapFrom(q => q.BusinessName));

            CreateMap<Business, UserProfileForReturn>()
                     .ForMember(p => p.BusinessName, option => option.MapFrom(q => q.Name));

            CreateMap<User, UserProfileForReturn>()
                .ForMember(p => p.BusinessName, option => option.MapFrom(q => q.Business.Name))
                .ForMember(p => p.Address, option => option.MapFrom(q => q.Business.Address))
                .ForMember(p => p.BusinessField, option => option.MapFrom(q => q.Business.BusinessField))
                .ForMember(p => p.City, option => option.MapFrom(q => q.Business.City))
                .ForMember(p => p.Country, option => option.MapFrom(q => q.Business.Country))
                .ForMember(p => p.EinOrVatNumber, option => option.MapFrom(q => q.Business.EinOrVatNumber))
                .ForMember(p => p.OwnershipType, option => option.MapFrom(q => q.Business.OwnershipType))
                .ForMember(p => p.Website, option => option.MapFrom(q => q.Business.Website))
                .ForMember(p => p.Zip, option => option.MapFrom(q => q.Business.Zip))
                .ForMember(p => p.State, option => option.MapFrom(q => q.Business.State))
                .ForMember(p => p.YearEstablish, option => option.MapFrom(q => q.Business.YearEstablish))
                ;

            CreateMap<SocialSummaryForReturn, SocialSummary>();
            CreateMap<SocialSummary, SocialSummaryForReturn>();

            CreateMap<User, UserBriefForReturn>()
                .ForMember(p => p.BusinessName, option => option.MapFrom(q => q.Business.Name));

            CreateMap<Reaction, ReactionForReturn>();
            CreateMap<SearchResult<Reaction>, SearchResult<ReactionForReturn>>();

            CreateMap<PostMention, MentionForReturn>()
                        .ForMember(q => q.Name, option => option.MapFrom(q => q.User.FullName))
                        .ForMember(q => q.ReferenceId, option => option.MapFrom(q => q.User.ReferenceId))
                        ;



            CreateMap<PostReport, PostReportForReturn>();
            CreateMap<PostReportForAdd, PostReport>();
            CreateMap<PostReportForReturn, PostReport>();
            CreateMap<SearchResult<PostReport>, SearchResult<PostReportForReturn>>();

        }


        private string getThumb(Attachment att)
        {
            if (string.IsNullOrWhiteSpace(att.Url))
                return string.Empty;
            var oldExtension = Path.GetExtension(att.Url);
            string newExtension = oldExtension;
            if (att.Type == FileType.Video)
                newExtension = ".jpg";
            return string.IsNullOrWhiteSpace(oldExtension) ? string.Empty : att.Url.Replace(oldExtension, $"_thumb{newExtension}");
        }

        private List<KeyValuePair<string, int>> getProductHealth(Product product)
        {
            List<KeyValuePair<string, int>> healthResults = new List<KeyValuePair<string, int>>();

            int editions_WithPrice_Count = 0;
            int editions_Uptodate_Count = 0;
            int editions_With_Spec_Count = 0;
            int editions_Total_Count = 0;

            int specifications_WithPrice_Count = 0;
            int specifications_Uptodate_Count = 0;
            int specifications_With_Valid_Urls_Count = 0;
            int specifications_Total_Count = 0;

            //int links_Outlier_Count = 0;
            int links_Success_Count = 0;
            int links_Total_Count = 0;

            List<double> productLinksPrices = new List<double>();

            foreach (var edition in product.Editions.Where(e => e.IsDeleted == false && e.Specifications.Count(s => s.IsDeleted == false) > 0))
            {
                editions_Total_Count++;
                if (edition.Specifications.Count > 0)
                    editions_With_Spec_Count++;
                if (DateTime.UtcNow - edition.UpdatedDate < TimeSpan.FromDays(1))
                    editions_Uptodate_Count++;
                if (edition.CurrentAverage > 0)
                    editions_WithPrice_Count++;

                foreach (var specification in edition.Specifications.Where(e => e.IsDeleted == false))
                {
                    specifications_Total_Count++;
                    if (specification.Links.Where(x => x.IsDeleted == false && x.LastStatus == LinkActivityStatus.Success).Count() > 0)
                        specifications_With_Valid_Urls_Count++;
                    if (DateTime.UtcNow - specification.UpdatedDate < TimeSpan.FromDays(1))
                        specifications_Uptodate_Count++;
                    if (specification.CurrentAverage > 0)
                        specifications_WithPrice_Count++;

                    productLinksPrices.AddRange(specification.Links.Where(x => x.IsDeleted == false && x.LastStatus == LinkActivityStatus.Success)
                        .Select(x => getPriceFromDescription(x.LastActivityDescription)).ToList());

                    links_Success_Count += specification.Links.Where(x => x.IsDeleted == false && x.LastStatus == LinkActivityStatus.Success).Count();
                    links_Total_Count += specification.Links.Where(x => x.IsDeleted == false).Count();
                }
            }

            if (editions_WithPrice_Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All editions should have price", editions_WithPrice_Count * 100 / editions_Total_Count));
            else
                healthResults.Add(new KeyValuePair<string, int>("All editions should have price", 0));

            if (editions_Uptodate_Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All editions price should be up to date", editions_Uptodate_Count * 100 / editions_Total_Count));
            else
                healthResults.Add(new KeyValuePair<string, int>("All editions price should be up to date", 0));

            if (editions_With_Spec_Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All editions should contain at least 1 specification", editions_With_Spec_Count * 100 / editions_Total_Count));
            else
                healthResults.Add(new KeyValuePair<string, int>("All editions should contain at least 1 specification", 0));

            if (specifications_WithPrice_Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All specifications should have price", specifications_WithPrice_Count * 100 / specifications_Total_Count));
            else
                healthResults.Add(new KeyValuePair<string, int>("All specifications should have price", 0));

            if (specifications_Uptodate_Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All specifications price should be up to date", specifications_Uptodate_Count * 100 / specifications_Total_Count));
            else
                healthResults.Add(new KeyValuePair<string, int>("All specifications price should be up to date", 0));

            if (specifications_With_Valid_Urls_Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All specifications should contain at least 1 valid url", specifications_With_Valid_Urls_Count * 100 / specifications_Total_Count));
            else
                healthResults.Add(new KeyValuePair<string, int>("All specifications should contain at least 1 valid url", 0));

            if (links_Success_Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All the links should be valid and have price", links_Success_Count * 100 / links_Total_Count));
            else
                healthResults.Add(new KeyValuePair<string, int>("All the links should be valid and have price", 0));

            if (productLinksPrices.Count > 0)
                healthResults.Add(new KeyValuePair<string, int>("All Product links prices shouldn't contain outlier(strange) values", getOutlierPercentage(productLinksPrices, links_Success_Count)));
            else
                healthResults.Add(new KeyValuePair<string, int>("All Product links prices shouldn't contain outlier(strange) values", 0));

            return healthResults;
        }

        private int getOutlierPercentage(List<double> productLinksPrices, int links_Success_Count)
        {
            List<double> outLierNumbers = new List<double>();
            List<double> normalNumbers = new List<double>();
            double avg = productLinksPrices.Average();
            double standardDeviation = Math.Sqrt(productLinksPrices.Average(v => Math.Pow(v - avg, 2)));
            foreach (double number in productLinksPrices)
            {
                if ((Math.Abs(number - avg)) > (2 * standardDeviation))
                    outLierNumbers.Add(number);
                else
                    normalNumbers.Add(number);
            }
            return normalNumbers.Count * 100 / links_Success_Count;
        }

        private double getPriceFromDescription(string lastActivityDescription)
        {
            var priceText = lastActivityDescription.Replace("Raw Price was:", string.Empty);
            double.TryParse(priceText, out double price);
            return price;
        }

        private List<string> getGrades(double currentAverage)
        {
            if (currentAverage >= 1 & currentAverage <= 99)
                return new List<string>() {
                    $"{Math.Round(currentAverage * 93 / 100,2)}",
                    $"{Math.Round(currentAverage * 86 / 100,2)}",
                    $"{Math.Round(currentAverage * 72 / 100,2)}",
                };
            else if (currentAverage >= 100 & currentAverage <= 500)
                return new List<string>() {
                    $"{Math.Round(currentAverage * 89 / 100,2)}",
                    $"{Math.Round(currentAverage * 78 / 100,2)}",
                    $"{Math.Round(currentAverage * 67 / 100,2)}",
                };
            else
                return new List<string>() {
                    $"{Math.Round(currentAverage * 94 / 100,2)}",
                    $"{Math.Round(currentAverage * 88 / 100,2)}",
                    $"{Math.Round(currentAverage * 80 / 100,2)}",
                };
        }

        private ActivityDayInfoForReturn getActivityInfo(LinkStatistics q)
        {
            return new ActivityDayInfoForReturn()
            {
                TimeFrame = q.LastActivityDate.Date,
                ActivityDayByStatus = new List<ActivityDayStatusCountForReturn>()
                {
                    new ActivityDayStatusCountForReturn()
                    {
                        Status = LinkActivityStatus.Success.ToString(),
                        Count = q.Success
                    },
                    new ActivityDayStatusCountForReturn()
                    {
                        Status = LinkActivityStatus.Failed_PriceNotFound.ToString(),
                        Count = q.Failed_PriceNotFound
                    },
                    new ActivityDayStatusCountForReturn()
                    {
                        Status = LinkActivityStatus.Failed_PageNotFound.ToString(),
                        Count = q.Failed_PageNotFound
                    },
                    new ActivityDayStatusCountForReturn()
                    {
                        Status = LinkActivityStatus.Failed_PriceNotMatchRule.ToString(),
                        Count = q.Failed_PriceNotMatchRule
                    },
                    new ActivityDayStatusCountForReturn()
                    {
                        Status = LinkActivityStatus.Failed_LinkBlocked.ToString(),
                        Count = q.Failed_LinkBlocked
                    },
                    new ActivityDayStatusCountForReturn()
                    {
                        Status = LinkActivityStatus.Failed_UnexpectedError.ToString(),
                        Count = q.Failed_UnexpectedError
                    },
                    new ActivityDayStatusCountForReturn()
                    {
                        Status = LinkActivityStatus.Failed_ServerUnavailable.ToString(),
                        Count = q.Failed_ServerUnavailable
                    }
                },
                Count = q.Total,
            };
        }
    }
    public class UtcDateConverter : ITypeConverter<DateTime, DateTime>
    {
        public DateTime Convert(DateTime source, DateTime destination, ResolutionContext context)
        {
            if (source.Kind != DateTimeKind.Utc)
            {
                var specified = DateTime.SpecifyKind(source, DateTimeKind.Utc);
                return specified;
            }
            return source;
        }
    }
}
