using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;
using NLog;
using NLog.Fluent;
using System;

namespace com.API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            NLog.Web.NLogBuilder.ConfigureNLog("nlog.config");
            var logger = LogManager.LoadConfiguration("nlog.config").GetCurrentClassLogger();

            try
            {
                logger
                    .Info()
                    .Message("Application starting with arguments [{args}]...", string.Join(',', args))
                   .Write();
                CreateHostBuilder(args).Build().Run();
                logger
                .Info()
                .Message($"Application stopped.")
                .Write();
            }
            catch (Exception ex)
            {
                logger.Error()
                    .Message($"Application failed to start :", ex.Message)
                    .Write();
                throw;
            }
            finally
            {
                NLog.LogManager.Shutdown();
            }

        }

        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    webBuilder.UseKestrel(options =>
                    {
                        options.Limits.MaxRequestBodySize = 104857600; //50MB
                    });
                    webBuilder.UseStartup<Startup>();
                });
            
            
    }
}
