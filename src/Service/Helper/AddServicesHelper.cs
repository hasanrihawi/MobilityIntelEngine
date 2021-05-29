using Amazon.CloudWatch;
using Amazon.S3;
using com.API.Models;
using com.Service.DataCalculatorAgent;
using com.Service.DataCollectorAgent;
using com.Service.Interfaces;
using com.Service.Pricing;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Service.DataAccess;
using Twilio;

namespace com.Service
{
    public static class AddServicesHelper
    {
        public static void AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            ///Main Services
            services.AddScoped<IBrandsService, BrandsService>();
            services.AddScoped<ICategoriesService, CategoriesService>();
            services.AddScoped<IEditionDailyService, EditionDailyService>();
            services.AddScoped<IEditionHourlyService, EditionHourlyService>();
            services.AddScoped<IEditionMonthlyService, EditionMonthlyService>();
            services.AddScoped<IProductsService, ProductsService>();
            services.AddScoped<ILinksService, LinksService>();
            services.AddScoped<IRawPricesService, RawPricesService>();
            services.AddScoped<ILinkActivitiesService, LinkActivitiesService>();
            services.AddScoped<IUsersService, UsersService>();
            services.AddScoped<IBusinessService, BusinessService>();
            services.AddScoped<IWatchListService, WatchListService>();
            services.AddScoped<IEditionsService, EditionsService>();
            services.AddScoped<IMarketService, MarketService>();
            services.AddScoped<IBrandsHourlyService, BrandsHourlyService>();
            services.AddScoped<IRawPriceSummaryService, RawPriceSummaryService>();
            services.AddScoped<ISpecificationHourlyService, SpecificationHourlyService>();
            services.AddScoped<ISpecificationDailyService, SpecificationDailyService>();
            services.AddScoped<ISpecificationMonthlyService, SpecificationMonthlyService>();
            services.AddScoped<ISpecificationsService, SpecificationsService>();
            services.AddScoped<ISeedService, SeedService>();

            services.AddScoped<IWatchChartsService, WatchChartsService>();
            services.AddScoped<IProvidersService, ProvidersService>();
            services.AddScoped<ITopicsService, TopicsService>();
            services.AddScoped<IUserTopicsService, UserTopicsService>();
            services.AddScoped<IEditionSearchEngineService, EditionSearchEngineService>();

            services.AddScoped<IPostsService, PostsService>();
            services.AddScoped<ICommentsService, CommentsService>();

            services.AddScoped<IImportService, ImportService>();

            services.AddScoped<IAttributeNamesService, AttributeNamesService>();
            services.AddScoped<IAttributeValuesService, AttributeValuesService>();
            services.AddScoped<IUserFollowingService, UserFollowingService>();
            services.AddScoped<ISocialSummaryService, SocialSummaryService>();
            services.AddScoped<IReactionService, ReactionService>();
            services.AddScoped<IUserBlockService, UserBlockService>();
            services.AddScoped<IPostReportService, PostReportService>();

            ///Agents
            services.AddScoped<IDataCollectorAgentService, DataCollectorAgentService>();
            services.AddScoped<IDataCalculatorAgentService, DataCalculatorAgentService>();

            ///Validation
            services.AddTransient<IValidator<BrandForAdd>, BrandValidator>();
            services.AddTransient<IValidator<BusinessForAdd>, BusinessValidator>();
            services.AddTransient<IValidator<AttributeValueForAdd>, AttributeValueValidator>();
            services.AddTransient<IValidator<AttributeValueForRename>, AttributeValueRenameValidator>();

            services.AddScoped<ValidationFilterAttribute>();

            ///Aws Services
            services.AddDefaultAWSOptions(configuration.GetAWSOptions());
            services.AddAWSService<IAmazonCloudWatch>();
            services.AddAWSService<IAmazonS3>();
            
            ///
            services.AddScoped<IAttendeeService, AttendeeService>();
            services.AddScoped<IMailer, Mailer>();
            services.AddScoped<ITagsService, TagsService>();
            services.AddScoped<IPhoneVerifier, PhoneVerifier>();
            services.AddScoped<IPricingService, PricingService>();
            services.AddScoped<IResourceService, ResourceService>();


            services.AddScoped<ILandingPageService, LandingPageService>();
            var appSettings = services.BuildServiceProvider().GetService<IOptions<AppSettings>>().Value;
            TwilioClient.Init(appSettings.TwilioSettings.AccountSID, appSettings.TwilioSettings.AuthToken);
        }

        public static void AddDbContext(this IServiceCollection services)
        {
            services.AddApplicationDbContext();
        }
    }
}
