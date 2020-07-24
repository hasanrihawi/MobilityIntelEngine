using com.Service.Interfaces;
using com.Shared.Core;
using com.Shared.Core.Consts;
using Microsoft.Extensions.DependencyInjection;
using Service.DataAccess;
using System;
using System.Collections.Generic;
using System.Text;

namespace com.Service
{
    public static class AddServicesHelper
    {
        public static void AddServices(this IServiceCollection services)
        {
            services.AddScoped<IBrandsService, BrandsService>();
            services.AddScoped<IProductsOverviewService, ProductsOverviewService>();
        }

        public static void AddDbContext(this IServiceCollection services)
        {
            services.AddApplicationDbContext();
        }

    }
}
