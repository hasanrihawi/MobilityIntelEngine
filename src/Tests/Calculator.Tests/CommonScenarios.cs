using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NUnit.Framework;
using Service.DataAccess;
using com.Service;
using System;
using Service.DataAccess.Repository;
using Microsoft.EntityFrameworkCore;
using com.Shared.Core.AppSettings;
using com.API.Models;
using System.Collections.Generic;
using com.Shared.Core.Consts.Attributes;
using System.Threading.Tasks;
using com.Service.Interfaces;
using com.Shared.Core.IOC;
using AutoMapper;
using com.Service.Mapping;

namespace Calculator.Tests
{
    public class CommonScenarios
    {
        private readonly ServiceCollection serviceCollection;
        private readonly IConfigurationRoot configuration;
        private IServiceScope serviceScope;

        public CommonScenarios()
        {
            serviceCollection = new ServiceCollection();
            configuration = new ConfigurationBuilder()
                                .AddJsonFile("appsettings.json")
                                .Build();
        }

        [SetUp]
        public void Setup()
        {
            serviceCollection.Configure<AppSettings>(configuration);

            serviceCollection.AddApplicationDbContext();
            serviceCollection.AddServices(configuration);
            serviceCollection.RegisterAppComponents();

            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mappingConfig.CreateMapper();
            serviceCollection.AddSingleton(mapper);

            serviceScope = serviceCollection.BuildServiceProvider().CreateScope();


            using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            //context.Database.EnsureDeleted();
            //context.Database.EnsureCreated();
        }

        [Test]
        public async Task BasicSeeding()
        {
            var productsService = serviceScope.ServiceProvider.GetRequiredService<IProductsService>();
            var product = await productsService.Add(new ProductForAdd()
            {
                CategoryName = "Phone",
                BrandName = "Apple",
                Name = "IPhone 2020"
            });

            var specificationsService = serviceScope.ServiceProvider.GetRequiredService<SpecificationsService>();
            var spec = await specificationsService.Add(new SpecificationForAdd()
            {
                ProductReferenceId = new Guid(product.ReferenceId),
                Attributes = new List<SpecificationAttributeForAdd>()
                {
                    new SpecificationAttributeForAdd()
                    {
                        AttributeName = AttributeNameConsts.Capacity,
                        AttributeValue = AttributeValueConsts.Capacity_64GB
                    }
                }
            });

            var linksService = serviceScope.ServiceProvider.GetRequiredService<LinksService>();
            await linksService.Add(new LinkForAdd() { ProviderReferenceId = new Guid("d36474c2-90c7-45bd-8ae9-57bbfd499f37"), SpecificationReferenceId = spec.ReferenceId, Urls = new List<string> { "www.amazon.com.mock" } });

            var rawPricesService = serviceScope.ServiceProvider.GetRequiredService<RawPricesService>();

            var rawPrice = await rawPricesService.Add<RawPriceForReturn, RawPriceForAgent>(new RawPriceForAgent() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 8:15"), Price = 630 });

            Assert.Pass();

            //return Task.CompletedTask();
        }

        [TearDown]
        public void TearDown()
        {
            serviceScope.Dispose();
        }
    }
}