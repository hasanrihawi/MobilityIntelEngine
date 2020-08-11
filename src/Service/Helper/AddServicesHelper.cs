using com.Service.DataCollectorAgent;
using com.Service.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Service.DataAccess;

namespace com.Service
{
    public static class AddServicesHelper
    {
        public static void AddServices(this IServiceCollection services)
        {
            services.AddScoped<IBrandsService, BrandsService>();
            services.AddScoped<ICategoriesService, CategoriesService>();
            services.AddScoped<IProductsOverviewService, ProductsOverviewService>();
            services.AddScoped<IProductsService, ProductsService>();
            services.AddScoped<IAccountsService, AccountsService>();
            services.AddScoped<ILinksService, LinksService>();
            services.AddScoped<IDataCollectorAgentService, DataCollectorAgentService>();
            services.AddScoped<IRowPricesService, RowPricesService>();
            services.AddScoped<ILinkActivitiesService, LinkActivitiesService>();
        }

        public static void AddDbContext(this IServiceCollection services)
        {
            services.AddApplicationDbContext();
        }

    }
}
