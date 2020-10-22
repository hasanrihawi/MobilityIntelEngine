using AutoMapper;
using com.API.Models.ImportModel;
using com.API.Models.ReturnModel;
using com.Service.Interfaces;
using com.Shared.Core;
using CsvHelper;
using Service.DataAccess.Interfaces;
using Service.DataAccess.Model;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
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
        private readonly IMapper mapper;

       // Dictionary<string, Type> csvMapper = new Dictionary<string, ProductRow>();
        public ImportService(ICurrentRequestData currentRequestData,
            IUnitOfWork unitOfWork,
            IProductsService productsService,
            ISpecificationsService specificationsService,
            IMapper mapper)
        {
            this.currentRequestData = currentRequestData;
            this.unitOfWork = unitOfWork;
            this.productsService = productsService;
            this.specificationsService = specificationsService;
            this.mapper = mapper;

            //csvMapper.Add("Laptop", typeof(LaptopProductRow));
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

                case "Desktop":
                    await importSpecifications<DesktopRow>(result, prodacuts, reader);
                    break;

                default:
                    throw new Exception("Category name is not supported");
            }

            return result;
        }

        private async Task<Dictionary<string, string>> products(ImportForReturn result, List<BaseRow> records)
        {
            foreach (var row in records)
                row.FixCommonIssues();

            Dictionary<string, string> prodacuts = new Dictionary<string, string>();
            var products = records.GroupBy(c => new { c.Product, c.Category, c.Brand });

            foreach (var item in products)
            {
                try
                {
                    var product = await unitOfWork.Repository<Product>().SingleOrDefaultAsync(x => x.Name.ToLower() == item.Key.Product.ToLower(), false);
                    if (product != null)
                    {
                        prodacuts.Add(item.Key.Product, product.ReferenceId.ToString());
                    }
                    else
                    {
                        var productResult = await productsService.Add(new API.Models.ProductForAdd() { Name = item.Key.Product, CategoryName = item.Key.Category, BrandName = item.Key.Brand });
                        prodacuts.Add(item.Key.Product, productResult.ReferenceId);
                    }
                }
                catch (Exception ex)
                {
                    result.Errors.Add(ex.ToString());
                    continue;
                }
            }

            return prodacuts;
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

                    await specificationsService.Add(spec);

                    result.SpecificationAdded += 1;

                }
                catch (DetailedException ex)
                {
                    if (ex.LocationCodePairs.Value == ErrorCodes.DuplicatedEntry)
                    {
                        result.SpecificationAlreadyAdded += 1;
                    }
                    else
                    {
                        result.Errors.Add(ex.ToString());
                    }
                    continue;
                }
                catch (Exception ex)
                {
                    result.Errors.Add(ex.ToString());
                    continue;
                }
            }
        }
       
    }
}
