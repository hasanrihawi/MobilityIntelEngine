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
using com.Shared.Core.Consts;
using com.Service.DataCalculatorAgent;
using System.Linq;

namespace Calculator.Tests
{
    public class CommonScenarios
    {
        private readonly ServiceCollection serviceCollection;
        private readonly IConfigurationRoot configuration;

        public CommonScenarios()
        {
            serviceCollection = new ServiceCollection();
            configuration = new ConfigurationBuilder()
                                .AddJsonFile("appsettings.json")
                                .Build();
        }

        [SetUp]
        public async Task Setup()
        {
            serviceCollection.Configure<AppSettings>(configuration);

            serviceCollection.AddApplicationDbContext();
            serviceCollection.AddServices(configuration);
            serviceCollection.RegisterAppComponents();

            serviceCollection.AddMemoryCache();

            var mappingConfig = new MapperConfiguration(mc =>
            {
                mc.AddProfile(new MappingProfile());
            });

            IMapper mapper = mappingConfig.CreateMapper();
            serviceCollection.AddSingleton(mapper);



            using var serviceScope = serviceCollection.BuildServiceProvider().CreateScope();
            using var context = serviceScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            context.Database.EnsureDeleted();
            context.Database.EnsureCreated();
            //DateTime dateTime = new DateTime(2020, 7, 27, 15, 53, 2, 901, DateTimeKind.Utc).AddTicks(8532);
            //var entity = context.Users.Add(new Service.DataAccess.Model.User() { BusinessId = 1, ReferenceId = Guid.Parse("a4757a78-9137-4303-aaa4-8f65141d915c"), ExternalReferenceId = "SeedUser2", FullName = "SysUser2", UserName = "SysUser", CreatedDate = dateTime, UpdatedDate = dateTime });
            //context.SaveChanges();

            //var use1 = context.Users.First(x => x.Id == 1);
            //use1.UserBlocks.Add(new Service.DataAccess.Model.UserBlock() { UserId = 1, BlockedUserId = entity.Entity.Id });
            //context.Users.Update(use1);
            //context.SaveChanges();
            //var use2 = context.Users.First(x => x.Id == 1);

            var seedService = serviceScope.ServiceProvider.GetService<ISeedService>();

            var SeedQuery = System.IO.File.ReadAllText("SeedQuery.sql");
            SeedQuery = MySqlHelper.Normalize(SeedQuery);
            var res = await seedService.ExecuteSqlCommandAsync(new CommandForExecute() { CommandText = SeedQuery });

            //context.Database.Migrate();
            await Seeding();
            await RunCalc();
        }

        [Test, Order(1)]
        public async Task CheckEditionCardPrices()
        {
            using (var serviceScope = serviceCollection.BuildServiceProvider().CreateScope())
            {
                DateTime.Parse("2020/09/01 20:10").SetCurrent();

                var editions = await serviceScope.ServiceProvider.GetRequiredService<IEditionsService>().Find<EditionForReturn>(new SearchCriteria());
                var edition = editions.Result.First();

                Assert.AreEqual(650, edition.CurrentAverage, "CurrentAverage");
                Assert.AreEqual(635, edition.Open, "Open");
                Assert.AreEqual(675, edition.Highest, "Highest");
                Assert.AreEqual(615, edition.Lowest, "Lowest");
                Assert.AreEqual(2.36, edition.Ratio, "Ratio");
            }
        }


        [Test, Order(2)]
        public async Task CheckEditionHourly()
        {
            using var serviceScope = serviceCollection.BuildServiceProvider().CreateScope();

            var editionHourlyService = serviceScope.ServiceProvider.GetRequiredService<IEditionHourlyService>();
            var editionsService = serviceScope.ServiceProvider.GetRequiredService<IEditionsService>();
            var editions = await editionsService.Find<EditionForReturn>(new SearchCriteria());
            var edition = editions.Result.First();

            DateTime.Parse("2020/09/01 20:10").SetCurrent();
            var historyHourly = await editionHourlyService.GetByIds(new Guid[] { edition.ReferenceId }, HourlyTimeFrameEnum.Day);
            var editionHourly = historyHourly.First();

            Assert.AreEqual(635, editionHourly.Values[0].AveragePrice, "HourlyEdition-1 AveragePrice Value");
            Assert.AreEqual(615, editionHourly.Values[1].AveragePrice, "HourlyEdition-2 AveragePrice Value");
            Assert.AreEqual(675, editionHourly.Values[2].AveragePrice, "HourlyEdition-3 AveragePrice Value");
            Assert.AreEqual(645, editionHourly.Values[3].AveragePrice, "HourlyEdition-4 AveragePrice Value");
            Assert.AreEqual(645, editionHourly.Values[4].AveragePrice, "HourlyEdition-5 AveragePrice Value");
            Assert.AreEqual(645, editionHourly.Values[5].AveragePrice, "HourlyEdition-6 AveragePrice Value");
            Assert.AreEqual(650, editionHourly.Values[6].AveragePrice, "HourlyEdition-7 AveragePrice Value");
            Assert.AreEqual(650, editionHourly.Values[7].AveragePrice, "HourlyEdition-8 AveragePrice Value");
        }

        [Test, Order(3)]
        public async Task CheckBrandsHourly()
        {
            using var serviceScope = serviceCollection.BuildServiceProvider().CreateScope();
            DateTime.Parse("2020/09/01 20:10").SetCurrent();

            var brandsHourlyService = serviceScope.ServiceProvider.GetRequiredService<IBrandsHourlyService>();
            var result = await brandsHourlyService.GetLastBrandRatio(DateTime.Parse("2020/09/01 20:10"));
            var appleRatio = result.FirstOrDefault(c => c.BrandName.Equals("Apple", StringComparison.InvariantCultureIgnoreCase));

            Assert.AreEqual(2.36, appleRatio.Ratio, "Ratio-1 Value");
        }

        [TearDown]
        public void TearDown()
        {
            //serviceScope.Dispose();
        }

        private async Task Seeding()
        {
            using var serviceScope = serviceCollection.BuildServiceProvider().CreateScope();
            var productsService = serviceScope.ServiceProvider.GetRequiredService<IProductsService>();
            var product = await productsService.Add(new ProductForAdd()
            {
                CategoryName = "Phone",
                BrandName = "Apple",
                Name = "IPhone 2020"
            });

            var specificationsService = serviceScope.ServiceProvider.GetRequiredService<ISpecificationsService>();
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

            var linksService = serviceScope.ServiceProvider.GetRequiredService<ILinksService>();
            await linksService.Add(new LinkForAdd() { SpecificationReferenceId = spec.ReferenceId, Urls = new List<string> { "https://www.amazon.com" } });

            var rawPricesService = serviceScope.ServiceProvider.GetRequiredService<IRawPricesService>();


            Environment.SetEnvironmentVariable(EnvironmentVariableConsts.ASPNETCORE_ENVIRONMENT, EnvironmentVariableConsts.Testing);

            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 12:15"), Price = 630 });
            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 12:40"), Price = 640 });

            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 13:15"), Price = 610 });
            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 13:40"), Price = 620 });

            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 14:10"), Price = 670 });
            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 14:50"), Price = 680 });

            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 15:10"), Price = 640 });
            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 15:50"), Price = 650 });

            /// empty hour  2020/09/01 16:00
            /// 
            /// empty hour  2020/09/01 17:00

            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 18:10"), Price = 645 });
            await rawPricesService.Add<RawPriceForReturn, RawPriceForAdd>(new RawPriceForAdd() { LinkId = 1, SpecificationId = 1, CreatedDate = DateTime.Parse("2020/09/01 18:50"), Price = 655 });

            /// empty hour  2020/09/01 19:00
            /// 
            /// empty hour  2020/09/01 20:00
        }

        private async Task RunCalc()
        {
            using (var serviceScope = serviceCollection.BuildServiceProvider().CreateScope())
            {

                var dataCollectorAgentService = serviceScope.ServiceProvider.GetRequiredService<IDataCalculatorAgentService>();

                DateTime.Parse("2020/09/01 19:10").SetCurrent();
                var processResult = await dataCollectorAgentService.Process();
            }

            using (var serviceScope = serviceCollection.BuildServiceProvider().CreateScope())
            {
                DateTime.Parse("2020/09/01 20:10").SetCurrent();

                var dataCollectorAgentService = serviceScope.ServiceProvider.GetRequiredService<IDataCalculatorAgentService>();
                var processResult = await dataCollectorAgentService.Process();
            }

            using (var serviceScope = serviceCollection.BuildServiceProvider().CreateScope())
            {
                DateTime.Parse("2020/09/01 20:50").SetCurrent();

                var dataCollectorAgentService = serviceScope.ServiceProvider.GetRequiredService<IDataCalculatorAgentService>();
                var processResult = await dataCollectorAgentService.Process();

            }
        }
    }
}