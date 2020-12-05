using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace SqlGeneratorApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string schemaName = "mobilityIntelDev";
            //string schemaName = "mobilityintedbcluster";
            StringBuilder productsBuilder = new StringBuilder();
            //int specCount = InsertProductEditionSpes(schemaName, productsBuilder);

            //InsertEditionHourly(schemaName, productsBuilder);

            //InsertEditionDaily(schemaName, productsBuilder);

            //InsertLinks(schemaName, productsBuilder, specCount);
            InsertLinks(schemaName, productsBuilder, 50);

            File.WriteAllText("d:\\productQuery.txt", productsBuilder.ToString());
        }

        private static void InsertLinks(string schemaName, StringBuilder productsBuilder, int specCount)
        {
            for (int i = 1; i < 350; i++)
            {
                string amazonquery = $"INSERT INTO `{schemaName}`.`Links` (`ReferenceId`,`CreatedDate`,`UpdatedDate`,`SpecificationId`,`ProviderId`,`IsActive`,`URL`,`CreatedById`,`NextTime`,`IsDeleted`) VALUES " +
                                $"(uuid(), curdate(), curdate(), '{i}', 1, 1, 'https://www.amazon.com/Samsung-Factory-Unlocked-Storage-Compatible/dp/B08H8DH3RM/ref=sr_1_5?dchild=1&keywords=Galaxy+A51&qid=1600969716&refinements=p_36%3A14674876011&rnid=14674871011&s=wireless&sr=1-5', 1, curdate(), 0); ";
                productsBuilder.AppendLine(amazonquery);
            }

            //List<ProductWithLinksItem> realProductsWithLinks;
            //using (StreamReader r = new StreamReader("products.json"))
            //{
            //    string json = r.ReadToEnd();
            //    realProductsWithLinks = JsonConvert.DeserializeObject<List<ProductWithLinksItem>>(json);
            //}
            //for (int specId = 1; specId < specCount; specId++)
            //{
            //    var currentRealProduct = realProductsWithLinks.ToArray()[random.Next(realProductsWithLinks.Count())];

            //    foreach (var amazonLink in currentRealProduct.AmazonLinks)
            //    {
            //        string amazonquery = $"INSERT INTO `{schemaName}`.`Links` (`ReferenceId`,`CreatedDate`,`UpdatedDate`,`SpecificationId`,`ProviderId`,`IsActive`,`URL`,`CreatedById`,`NextTime`,`IsDeleted`) VALUES " +
            //        $"(uuid(), curdate(), curdate(), '{specId}', 1, 1, '{amazonLink}', 1, curdate(), 0); ";
            //        productsBuilder.AppendLine(amazonquery);
            //    }

            //    foreach (var epayLink in currentRealProduct.EbayLinks)
            //    {
            //        string epayquery = $"INSERT INTO `{schemaName}`.`Links` (`ReferenceId`,`CreatedDate`,`UpdatedDate`,`SpecificationId`,`ProviderId`,`IsActive`,`URL`,`CreatedById`,`NextTime`,`IsDeleted`) VALUES " +
            //        $"(uuid(), curdate(), curdate(), '{specId}', 2, 1, '{epayLink}', 1, curdate(), 0); ";
            //        productsBuilder.AppendLine(epayquery);
            //    }
            //}
        }

        private static void InsertEditionDaily(string schemaName, StringBuilder productsBuilder)
        {
            for (int eId = 5; eId < 10; eId++)
            {
                DateTime startDate = new DateTime(2019, 1, 1, 0, 0, 0);
                var difference = DateTime.Now - startDate;
                var randomd = new Random();
                int basePrice = 300 * randomd.Next(2, 5);
                for (int i = 0; i <= difference.Days; i++)
                {
                    var currentDay = startDate.AddDays(i);

                    double averagePrice = basePrice + randomd.Next(-10, 20);
                    double open = basePrice + randomd.Next(-50, 50);
                    double close = basePrice + randomd.Next(-50, 50);
                    double highest = basePrice + randomd.Next(50, 100);
                    double lowest = basePrice + randomd.Next(-100, -50);
                    double ratio = Math.Round((((close - open) / open) * 100), 2);

                    string query = $"INSERT INTO `{schemaName}`.`EditionDaily` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `EditionId`, `AveragePrice`, `Open`, `Close`, `Highest`, `Lowest`, `Ratio`, `TimeFrame`) " +
                        $"VALUES (uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', {eId}, {averagePrice}, {open}, {close}, {highest}, {lowest}, {ratio}, '{currentDay:yyyy-MM-dd HH:mm:ss}');";
                    productsBuilder.AppendLine(query);
                }
            }
        }

        private static void InsertEditionHourly(string schemaName, StringBuilder productsBuilder)
        {
            for (int eId = 5; eId < 10; eId++)
            {
                DateTime startDate = new DateTime(2020, 8, 25, 8, 0, 0).ToUniversalTime();
                var difference = DateTime.UtcNow - startDate;
                var randomd = new Random();
                int basePrice = 300 * randomd.Next(2, 5);
                for (int i = 0; i <= difference.Days; i++)
                {
                    int dayPrice = basePrice + randomd.Next(-10, 30);
                    var currentDay = startDate.AddDays(i);
                    for (int z = 0; z <= 9; z++)
                    {
                        int currentAverage = dayPrice + randomd.Next(-5, 5);
                        string query = $"INSERT INTO `{schemaName}`.`EditionHourly` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `EditionId`, `AveragePrice`, `TimeFrame`) " +
                                            $"VALUES (uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', {eId}, {currentAverage}, '{currentDay:yyyy-MM-dd HH:mm:ss}');";
                        productsBuilder.AppendLine(query);
                        currentDay = currentDay.AddHours(1);
                    }
                }
            }
        }

        private static int InsertProductEditionSpes(string schemaName, StringBuilder productsBuilder)
        {
            List<dynamic> allBrands;
            using (StreamReader r = new StreamReader("AllBrands.json"))
            {
                string json = r.ReadToEnd();
                allBrands = JsonConvert.DeserializeObject<List<dynamic>>(json);
            }

            List<CategoriesWithAttributesAndValues> categoriesWithAttributesAndValues;
            using (StreamReader r = new StreamReader("CategoriesWithAttributesAndValues.json"))
            {
                string json = r.ReadToEnd();
                categoriesWithAttributesAndValues = JsonConvert.DeserializeObject<List<CategoriesWithAttributesAndValues>>(json);
            }
            int productId = 1;
            int editionId = 1;
            int specificationId = 1;
            int editionAttributeId = 1;
            int specificationAttributeId = 1;
            foreach (var brand in allBrands)
            {
                foreach (var categoryGroup in categoriesWithAttributesAndValues.GroupBy(x => x.categoryName))
                {
                    string productName = RandomProductName();

                    productsBuilder.AppendLine($"INSERT INTO `{schemaName}`.`Products` (`Id`, `ReferenceId`, " +
                    $"`IsDeleted`, `CreatedDate`, `UpdatedDate`, `CategoryId`, `BrandId`, `Name`, " +
                    $"`IsActive`, `CreatedById`) VALUES ('{productId}', uuid(), '0', '2020-07-27 15:53:02.901853', " +
                    $"'2020-07-27 15:53:02.901853', '{categoryGroup.First().categoryId}', '{brand.Id}', '{productName}', '1', '1');  ");

                    var cgEditions = categoryGroup.Where(x => x.IsEditionAttribute == "1");
                    var cgSpecs = categoryGroup.Where(x => x.IsEditionAttribute == "0");

                    var editionAttributes = categoryGroup.Where(x => x.IsEditionAttribute == "1").GroupBy(x => x.attributeName);
                    var specAttributes = categoryGroup.Where(x => x.IsEditionAttribute == "0").GroupBy(x => x.attributeName);

                    // add 5 editions
                    for (int i = 0; i < 5; i++)
                    {
                        var currentEditionAttributes = editionAttributes.Select(x => x.ToArray()[random.Next(x.Count())]).ToList();
                        var randomd = new Random();
                        int editionPrice = 200 * randomd.Next(2, 10);
                        double editionAveragePrice = editionPrice + randomd.Next(-50, 50);
                        double editionOpen = editionPrice + randomd.Next(-50, 50);
                        double editionClose = editionPrice + randomd.Next(-50, 50);
                        double editionHighest = editionPrice + randomd.Next(50, 100);
                        double editionLowest = editionPrice + randomd.Next(-100, -50);
                        double editionRatio = Math.Round((((editionClose - editionOpen) / editionOpen) * 100), 2);
                        string editionName = $"{productName}: {string.Join(' ', currentEditionAttributes.Select(x => x.attributeValue))}";

                        productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`Editions` " +
                            $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `ProductId`, `Name`, `Open`, `Close`, `Highest`, `Lowest`, `CurrentAverage`, `Ratio`, `CreatedById`, `IsActive`)" +
                            $" VALUES " +
                        $"('{editionId}', uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', '{productId}', '{editionName}', '{editionOpen}', '{editionClose}', '{editionHighest}', '{editionLowest}', '{editionAveragePrice}', '{editionRatio}', '1', '1');  ");

                        // add the current edition Attributes
                        foreach (var currentEditionAttribute in currentEditionAttributes)
                        {
                            productsBuilder.AppendLine($"INSERT INTO `{schemaName}`.`EditionAttribute` (`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `EditionId`, `AttributeNameId`, `AttributeValueId`) VALUES     "
                                + $" ('{editionAttributeId}', uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', '{editionId}', '{currentEditionAttribute.attributeNameId}', '{currentEditionAttribute.attributeValueId}');   ");
                            editionAttributeId++;
                        }

                        // add 5 Specifications
                        for (int y = 0; y < 5; y++)
                        {
                            var currentSpecAttributes = specAttributes.Select(x => x.ToArray()[random.Next(x.Count())]).ToList();
                            string specificationName = $"{productName}: {string.Join(' ', currentEditionAttributes.Select(x => x.attributeValue))} {string.Join(' ', currentSpecAttributes.Select(x => x.attributeValue))}";
                            productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`Specifications` (`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `EditionId`, `Name` ,`Open`, `Close`, `Highest`, `Lowest`, `CurrentAverage`, `Ratio`, `IsActive`) VALUES  "
                                + $"   ('{specificationId}', uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', '{editionId}', '{specificationName}', '0', '0', '0', '0', '555', '6', '1');");

                            // add the current edition Attributes to the Specification as well
                            foreach (var currentEditionAttribute in currentEditionAttributes)
                            {
                                productsBuilder.AppendLine($"INSERT INTO `{schemaName}`.`SpecificationAttribute` (`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `SpecificationId`, `AttributeNameId`, `AttributeValueId`, `IsEditionAttribute`)  VALUES     "
                                + $" ('{specificationAttributeId}', uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', '{specificationId}', '{currentEditionAttribute.attributeNameId}', '{currentEditionAttribute.attributeValueId}', '1');   ");
                                specificationAttributeId++;
                            }
                            // add the current specification Attributes
                            foreach (var currentSpecAttribute in currentSpecAttributes)
                            {
                                productsBuilder.AppendLine($"INSERT INTO `{schemaName}`.`SpecificationAttribute` (`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `SpecificationId`, `AttributeNameId`, `AttributeValueId`, `IsEditionAttribute`)  VALUES     "
                                + $" ('{specificationAttributeId}', uuid(), '0', '2020-07-27 15:53:02.901853', '2020-07-27 15:53:02.901853', '{specificationId}', '{currentSpecAttribute.attributeNameId}', '{currentSpecAttribute.attributeValueId}', '0');   ");
                                specificationAttributeId++;
                            }
                            specificationId++;
                        }
                        editionId++;
                    }
                    productId++;
                }
            }
            return specificationId;
        }

        private static readonly Random random = new Random();
        static List<string> lines = null;

        public static string RandomProductName()
        {
            int currentYear = DateTime.Now.Year;
            int i = 0;
            if (lines == null || lines.Count() == 0)
            {
                lines = File.ReadAllLines(@"productsNamesFake.txt").Select(x => x + $"{currentYear - i}").ToList();
                i++;
            }
            var r = new Random();
            var randomLineNumber = r.Next(0, lines.Count() - 1);
            var line = lines[randomLineNumber];
            lines.Remove(line);
            return line;
        }
    }
}