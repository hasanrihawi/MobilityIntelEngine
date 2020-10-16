using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SeedGeneratorProd
{
    class Program
    {
        static void Main(string[] args)
        {
            string schemaName = "mobilityIntelDev";

            StringBuilder productsBuilder = new StringBuilder();
            var brands = ReadStringFile("Brand");

            for (int i = 0; i < brands.Count; i++)
            {
                var brand = brands[i];
                brand.Id = i + 1;
                productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`Brands` " +
                $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`) " +
                $" VALUES " +
                $"('{brand.Id}', uuid(), '0', curdate(), curdate(), '{brand.Name}', '1');");
            }

            var attName = "Capacity";
            var capacities = ReadStringFile(attName);
            for (int i = 0; i < capacities.Count; i++)
            {
                var capacity = capacities[i];
                capacity.Id = i + 1;
           
                productsBuilder.AppendLine($" INSERT INTO `{schemaName}`.`AttributeNames` " +
                $"(`Id`, `ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`) " +
                $" VALUES " +
                $"('{capacity.Id}', uuid(), '0', curdate(), curdate(), '{capacity.Name}', '1');");

                //att values
            }

        }

        private static List<Attribute> ReadStringFile(string fileName)
        {
            var text = File.ReadAllLines($"Files/Input/{fileName}.txt");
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
