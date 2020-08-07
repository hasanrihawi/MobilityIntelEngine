using com.Shared.Core.AppSettings;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
        public static readonly Microsoft.Extensions.Logging.LoggerFactory _myLoggerFactory = new LoggerFactory(new[] { new Microsoft.Extensions.Logging.Debug.DebugLoggerProvider() });

        public static void AddApplicationDbContext(this IServiceCollection services)
        {
            var appSettings = services.BuildServiceProvider().GetService<IOptions<AppSettings>>().Value;

            services.AddDbContextPool<ApplicationDbContext>(options => options.UseMySql(appSettings.ConnectionStrings.DefaultConnection).UseLoggerFactory(_myLoggerFactory));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddHttpContextAccessor();
        }
    }
}
