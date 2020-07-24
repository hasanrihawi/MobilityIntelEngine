using com.Shared.Core.AppSettings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.DataAccess
{
    public static class DBContextInstaller
    {
        public static void AddApplicationDbContext(this IServiceCollection services)
        {
            var appSettings = services.BuildServiceProvider().GetService<IOptions<AppSettings>>().Value;

            services.AddDbContextPool<ApplicationDbContext>(options => options.UseMySql(appSettings.ConnectionStrings.DefaultConnection));
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            //services.AddScoped<IBaseRepository, AppRepository>();
        }
    }
}
