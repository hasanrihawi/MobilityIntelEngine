using com.Shared.Core.AppSettings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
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

            services.AddDbContextPool<ApplicationDbContext>((serviceProvider, optionsBuilder) =>
            {
                optionsBuilder.UseMySql(appSettings.ConnectionStrings.DefaultConnection,
                                    new MySqlServerVersion(new Version(8, 0, 20)),
                                        options => options.EnableRetryOnFailure())/*.UseLoggerFactory(_myLoggerFactory)*/;

                optionsBuilder.EnableSensitiveDataLogging(true);
                

            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddHttpContextAccessor();
        }
    }
}
