using AutoMapper;
using com.API.Models;
using com.API.Models.ImportModel;
using com.API.Models.ReturnModel;
using com.Service.Interfaces;
using com.Shared.Core;
using CsvHelper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace com.Service
{
    public class ImportService : IImportService
    {
        private readonly ICurrentRequestData currentRequestData;
        private readonly IUnitOfWork unitOfWork;
        private readonly IProductsService productsService;
        private readonly ISpecificationsService specificationsService;
        private static List<CategoryInfo> categories;
        public ImportService(ICurrentRequestData currentRequestData,
            IUnitOfWork unitOfWork,
            IProductsService productsService,
            IHostingEnvironment hostingEnvironment,
            ISpecificationsService specificationsService)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.productsService = productsService;
            this.specificationsService = specificationsService;

            ReadJsonFile();
        }

        public async Task<ImportForReturn> Import(Stream stream, string categoryName)
        {
            var result = new ImportForReturn();

            using var reader = new StreamReader(stream);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            csv.Configuration.TrimOptions = CsvHelper.Configuration.TrimOptions.Trim;

            var records = csv.GetRecords<BaseRow>().ToList();

            result.RowCount = records.Count();
            Dictionary<string, string> prodacuts = await products(result, records);

            switch (categoryName)
            {
                case "Phone":
                    await importSpecifications<PhoneRow>(result, prodacuts, reader);
                    break;

                case "Tablet":
                    await importSpecifications<TabletRow>(result, prodacuts, reader);
                    break;

                case "SmartWatch":
                    await importSpecifications<SmartWatchRow>(result, prodacuts, reader);
                    break;

                case "Laptop":
                    await importSpecifications<LaptopRow>(result, prodacuts, reader);
                    break;

                case "Headphone":
                    await importSpecifications<HeadphoneRow>(result, prodacuts, reader);
                    break;

                case "TV Box":
                    await importSpecifications<TVBoxRow>(result, prodacuts, reader);
                    break;

                case "Television":
                    await importSpecifications<TelevisionRow>(result, prodacuts, reader);
                    break;

                case "Desktop":
                    await importSpecifications<DesktopRow>(result, prodacuts, reader);
                    break;

                case "Monitor":
                    await importSpecifications<MonitorRow>(result, prodacuts, reader);
                    break;

                case "Printer":
                    await importSpecifications<PrinterRow>(result, prodacuts, reader);
                    break;

                case "Gaming Console":
                    await importSpecifications<GamingConsoleRow>(result, prodacuts, reader);
                    break;

                case "Photocopier":
                    await importSpecifications<PhotocopierRow>(result, prodacuts, reader);
                    break;

                case "Streaming Player":
                    await importSpecifications<StreamingPlayerRow>(result, prodacuts, reader);
                    break;

                default:
                    throw new Exception("Category name is not supported, ensure CSV file name has correct category name");
            }

            return result;
        }

        private async Task<Dictionary<string, string>> products(ImportForReturn result, List<BaseRow> records)
        {
            foreach (var row in records)
                row.FixCommonIssues();

            Dictionary<string, string> finalProducts = new Dictionary<string, string>();
            var products = records.GroupBy(c => new { Product = c.Product, Category = c.Category, Brand = c.Brand });

            foreach (var item in products)
            {
                try
                {
                    var product = await unitOfWork.Repository<Product>().SingleOrDefaultAsync(x => x.Name.ToLower() == item.Key.Product.ToLower(), false);
                    if (product != null)
                    {
                        finalProducts.Add(item.Key.Product, product.ReferenceId.ToString());
                    }
                    else
                    {
                        var productResult = await productsService.Add(new API.Models.ProductForAdd() { Name = item.Key.Product, CategoryName = item.Key.Category, BrandName = item.Key.Brand });
                        finalProducts.Add(item.Key.Product, productResult.ReferenceId);
                    }
                }
                catch (Exception ex)
                {
                    this.Log().LogError(ex, $"adding product {item.Key.Product}");
                    result.Errors.Add(ex.ToString());
                    continue;
                }
            }

            return finalProducts;
        }

        private async Task importSpecifications<T>(ImportForReturn result, Dictionary<string, string> prodacuts, StreamReader reader) where T : BaseRow
        {
            reader.BaseStream.Position = 0;
            reader.DiscardBufferedData();

            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            csv.Configuration.TrimOptions = CsvHelper.Configuration.TrimOptions.Trim;

            var Spec = csv.GetRecords<T>().ToList();

            foreach (var item in Spec)
            {
                try
                {
                    var spec = new API.Models.SpecificationForAdd()
                    {
                        ProductReferenceId = Guid.Parse(prodacuts[item.Product])
                    };

                    spec.Attributes = item.GenerateAttributes();

                    var cat = categories.FirstOrDefault(c => c.Name.ToLower() == item.Category.ToLower());

                    var attributeForAdds = new List<SpecificationAttributeForAdd>();

                    if (cat != null)
                    {
                        foreach (var attribute in spec.Attributes)
                        {
                            if (cat.MandatoryAttributes.Contains(attribute.AttributeName))
                            {
                                attributeForAdds.Add(attribute);
                            }
                            else if (!attribute.AttributeValue.Contains("N/A"))
                            {
                                attributeForAdds.Add(attribute);
                            }
                        }

                        spec.Attributes = attributeForAdds;
                    }
                    else
                        throw new Exception("Category is null, not found in Category.json");


                    await specificationsService.Add(spec, true);

                    result.SpecificationAdded += 1;

                }
                catch (DetailedException ex)
                {
                    if (ex.LocationCodePairs.Value == ErrorCodes.DuplicatedEntry)
                    {
                        result.SpecificationAlreadyAdded += 1;
                    }
                    else if (ex.LocationCodePairs.Value == ErrorCodes.MandatoryFieldsNotProvided)
                    {
                        result.Errors.Add(ex.ToString());
                        this.Log().LogError(ex, $"Row Number {item.ID} MandatoryFieldsNotProvided");
                    }
                    else
                    {
                        result.Errors.Add(ex.ToString());
                        this.Log().LogError(ex, $"Row Number {item.ID} has error");
                    }
                    continue;
                }
                catch (Exception ex)
                {
                    this.Log().LogError(ex, $"Row Number {item.ID} has error");
                    result.Errors.Add(ex.ToString());
                    continue;
                }
            }
        }

        private static void ReadJsonFile()
        {

            if (categories != null)
                return;

            var dir = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
            string categoryFullPath = Path.Combine(dir, "Category.json");


            using (StreamReader r = new StreamReader(categoryFullPath))
            {
                string json = r.ReadToEnd();
                categories = JsonConvert.DeserializeObject<List<CategoryInfo>>(json);
            }
        }
    }

    public class CategoryInfo
    {
        public string Sort { get; set; }
        public string Name { get; set; }
        public List<string> MandatoryAttributes { get; set; }
        public List<string> OptionalAttributes { get; set; }

    }
}
