using System;
using System.Linq;
using com.API.Controllers;
using com.API.Extensions;
using com.API.Middleware;
using com.Service.Authentication;
using com.Shared.Core;
using com.Shared.Core.AppSettings;
using com.Shared.Core.Consts;
using com.Shared.Core.DomainEvent;
using com.Shared.Core.IOC;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Microsoft.IdentityModel.Logging;
using com.Service;
using Microsoft.OpenApi.Models;
using AutoMapper;
using com.Service.Mapping;
using System.Collections.Generic;
using Swashbuckle.AspNetCore.SwaggerGen;
using FluentValidation.AspNetCore;
using Service.DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Converters;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.Extensions.FileProviders;
using System.IO;

namespace com.API
{
    public class Startup
    {
        private readonly IWebHostEnvironment env;

        public Startup(IConfiguration configuration, IWebHostEnvironment env)
        {
            Configuration = configuration;
            this.env = env;
        }

        public IConfiguration Configuration { get; }

        // This method gets called by the runtime. Use this method to add services to the container.
        public void ConfigureServices(IServiceCollection services)
        {
            this.Log().LogInformation("STARTED", "Call to Configure()...");

            try
            {
                services.AddDomainEvents();
                services.AddJsonSettings();
                services.AddAppSettings(Configuration);
                services.RegisterAppComponents();
                services.AddMemoryCache();
                services.AddCorsPolicy();

                services.AddSwaggerGen(options =>
                {
                    options.SwaggerDoc("v1", new OpenApiInfo { Title = env.EnvironmentName + " - Experience API", Version = "v1" });
                    options.EnableAnnotations();

                    options.AddSecurityDefinition("bearer", new OpenApiSecurityScheme
                    {
                        Type = SecuritySchemeType.Http,
                        BearerFormat = "JWT",
                        In = ParameterLocation.Header,
                        Scheme = "bearer"
                    });
                    options.OperationFilter<AuthenticationRequirementsOperationFilter>();

                });

                var appSettings = services.BuildServiceProvider().GetService<IOptions<AppSettings>>().Value;
                services.AddAuthorization(options =>
                {
                    options.AddPolicy(ConfigurationConsts.AuthorizationPolicy,
                        policy =>
                        {
                            policy.RequireClaim(ConfigurationConsts.PermissionsConst, appSettings.AuthenticationSettings.RequiredPermissions);
                        });
                });
                services.AddAuthentication(appSettings.AuthenticationSettings);
                services.AddNotificationClient(appSettings);
                services.AddDbContext();
                services.AddServices(Configuration);
                services.AddControllers(op =>
                {
                    op.Filters.Add(typeof(ValidationFilterAttribute));
                }).SetCompatibilityVersion(CompatibilityVersion.Version_3_0)
                .AddNewtonsoftJson(opts => opts.SerializerSettings.Converters.Add(new StringEnumConverter()));
                services.Configure<FormOptions>(options => options.MultipartBodyLengthLimit = long.MaxValue);

                services.AddHealthChecks().AddCheck<ApiHealthCheck>("api");
                services.AddFilters();
                services.Configure<ApiBehaviorOptions>(options =>
                {
                    options.SuppressModelStateInvalidFilter = true;
                });

                // Auto Mapper Configurations
                var mappingConfig = new MapperConfiguration(mc =>
                {
                    mc.AddProfile(new MappingProfile());
                });
                IMapper mapper = mappingConfig.CreateMapper();
                services.AddSingleton(mapper);

                services.AddMvcCore().AddFluentValidation(fvc =>
                {
                    fvc.RunDefaultMvcValidationAfterFluentValidationExecutes = false;
                });

            }
            catch (Exception exceptionDuringConfigure)
            {
                this.Log().LogInformation("APPLICATION_FAILED_TO_START",
                    exceptionDuringConfigure, "Application failed to start");
                throw;
            }
        }


        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env, IHostApplicationLifetime applicationLifetime)
        {
            app.UseApplicationForwardedHeaders();

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();
                IdentityModelEventSource.ShowPII = true;
            }
            applicationLifetime.RegisterApplicationLifetimeEvents();

            app.UseMiddleware<LoggingMiddleware>();
            app.UseMiddleware<ExceptionMiddleware>();

            // Enable middleware to serve generated Swagger as a JSON endpoint.
            app.UseSwagger();

            // Enable middleware to serve swagger-ui (HTML, JS, CSS, etc.), specifying the Swagger JSON endpoint.
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "Experience API V1"));

            app.UseHttpsRedirection();

            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();
            app.UseCors(PoliciesConsts.AllowAll);
            var options = new HealthCheckOptions
            {
                ResponseWriter = async (c, r) =>
                {
                    c.Response.ContentType = "application/json";
                    var result = JsonConvert.SerializeObject(new
                    {
                        status = r.Status.ToString(),
                        data = r.Entries.Select(e => new { key = e.Key, value = e.Value.Status.ToString() })
                    });
                    await c.Response.WriteAsync(result);
                }
            };
            app.UseHealthChecks("/health", options);
            app.UseStaticFiles(); // <-- don't forget this
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), @"wwwroot/.well-known")),
                RequestPath = new PathString("/.well-known"),
                ServeUnknownFileTypes = true
            });
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
            UpdateDatabase(app);

        }

        private void UpdateDatabase(IApplicationBuilder app)
        {
            using var serviceScope = app.ApplicationServices.GetRequiredService<IServiceScopeFactory>().CreateScope();
            using var context = serviceScope.ServiceProvider.GetService<ApplicationDbContext>();
            context.Database.Migrate();
        }
    }



    public class AuthenticationRequirementsOperationFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            if (operation.Security == null)
                operation.Security = new List<OpenApiSecurityRequirement>();


            var scheme = new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "bearer" } };
            operation.Security.Add(new OpenApiSecurityRequirement
            {
                [scheme] = new List<string>()
            });
        }
    }
}