using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SeedGeneratorProd
{
    class Program
    {
        static void Main(string[] args)
        {
            string schemaName = "mobilityIntelProd";

            StringBuilder productsBuilder = new StringBuilder();

            string currentDirectory = $"{Directory.GetCurrentDirectory()}\\Files\\Input";

            string brandFullPath = Directory.GetFiles(currentDirectory, @"Brand.txt", SearchOption.AllDirectories)[0];
            var brands = ReadStringFile(brandFullPath);

            int brandId = 1;
            foreach (var brand in brands)
            {
                productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`Brands` " +
                $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`) " +
                $" VALUES " +
                $"('{brandId}', uuid(), '0', curdate(), curdate(), '{brand.Name.Trim()}', '1');");
                brandId++;
            }

            FileInfo[] fileArray = new DirectoryInfo("Files/Input/AttributesNamesValues/").GetFiles("*.txt");

            int attNameId = 1;
            int attValueId = 1;
            foreach (var file in fileArray)
            {
                var attributeName = file.Name.Replace(".txt", string.Empty).Trim();
                // insert attribute name
                productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`AttributeNames` " +
                $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`) " +
                $" VALUES " +
                $"('{attNameId}', uuid(), '0', curdate(), curdate(), '{attributeName}', '1');");

                // insert attribute values
                var attributesValues = ReadStringFile(file.FullName);
                foreach (var attributeValue in attributesValues)
                {
                    string attributeValue_Name = attributeValue.Name.Trim();
                    if (attributeValue.Name == "N/A")
                        attributeValue_Name = $"{attributeName}(N/A)";
                    productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`AttributeValues` " +
                    $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `AttributeNameId`, `Value`, `CreatedById`, `Sort`)" +
                    $" VALUES " +
                    $"('{attValueId}', uuid(), '0', curdate(), curdate(), '{attNameId}', '{attributeValue_Name}', '1', '{attributeValue.Sort}');");
                    attValueId++;
                }
                attNameId++;
            }


            string categoryFullPath = Directory.GetFiles(currentDirectory, @"Category.json", SearchOption.AllDirectories)[0];
            var categories = ReadJsonFile(categoryFullPath);

            int categoryId = 1;
            int categoryAttributeId = 1;
            foreach (var category in categories)
            {
                // insert category
                productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`Categories` " +
                $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`)" +
                $" VALUES " +
                $"('{categoryId}', uuid(), '0', curdate(), curdate(), '{category.Name.Trim()}', '1');");

                foreach (var categoryMandatoryAttributeName in category.MandatoryAttributes)
                {
                    productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`CategoryAttributes` " +
                    $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `CategoryId`, `AttributeNameId`, `IsEditionAttribute`)" +
                    $" VALUES " +
                    $"('{categoryAttributeId}', uuid(), '0', curdate(), curdate(), '{categoryId}', (select Id from AttributeNames where Name = '{categoryMandatoryAttributeName.Trim()}' limit 1) , '1'); ");
                    categoryAttributeId++;
                }
                foreach (var categoryOptionalAttributeName in category.OptionalAttributes)
                {
                    productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`CategoryAttributes` " +
                    $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `CategoryId`, `AttributeNameId`, `IsEditionAttribute`)" +
                    $" VALUES " +
                    $"('{categoryAttributeId}', uuid(), '0', curdate(), curdate(), '{categoryId}', (select Id from AttributeNames where Name = '{categoryOptionalAttributeName.Trim()}' limit 1) , '0'); ");
                    categoryAttributeId++;
                }
                categoryId++;
            }
            var sqlSeedQuery = productsBuilder.ToString();
        }

        private static List<Attribute> ReadJsonFile(string categoryFullPath)
        {
            List<Attribute> array;
            using (StreamReader r = new StreamReader(categoryFullPath))
            {
                string json = r.ReadToEnd();
                array = JsonConvert.DeserializeObject<List<Attribute>>(json);
            }
            return array;
        }

        private static List<Attribute> ReadStringFile(string fullName)
        {
            var text = File.ReadAllLines(fullName);
            List<Attribute> Attributes = new List<Attribute>();
            foreach (var line in text)
            {
                var values = line.Split('	');
                Attributes.Add(new Attribute()
                {
                    Sort = values[0],
                    Name = values[1],
                });
            }

            return Attributes;
        }
    }
}
