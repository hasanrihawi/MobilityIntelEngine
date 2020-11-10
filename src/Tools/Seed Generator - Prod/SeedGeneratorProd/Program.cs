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
            StringBuilder productsBuilder = new StringBuilder();

            #region StoredProcedures

            productsBuilder.AppendLine(@"DELIMITER $$
                            DROP PROCEDURE IF EXISTS `InsertBrands`$$
                            CREATE PROCEDURE InsertBrands(
                                IN BrandName VARCHAR(255)
                            )
                            BEGIN
                                IF NOT EXISTS (SELECT 1 FROM Brands WHERE Name=BrandName) Then
		                            INSERT INTO Brands (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`)  
			                            VALUES (uuid(), '0', curdate(), curdate(), BrandName, '1');
                                END IF;
                            END $$
                            DELIMITER ;");

            productsBuilder.AppendLine(@"DELIMITER $$
                            DROP PROCEDURE IF EXISTS `InsertAttributeNames`$$
                            CREATE PROCEDURE InsertAttributeNames(
                                IN AttributeName VARCHAR(255)
                            )
                            BEGIN
                                IF NOT EXISTS (SELECT 1 FROM `AttributeNames` WHERE Name=AttributeName) Then
		                             INSERT INTO `AttributeNames` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`)  
			                            VALUES (uuid(), '0', curdate(), curdate(), AttributeName, '1');
                                END IF;
                            END $$
                            DELIMITER ;");

            productsBuilder.AppendLine(@"DELIMITER $$
                    DROP PROCEDURE IF EXISTS `InsertAttributeValues`$$
                    CREATE PROCEDURE InsertAttributeValues(
                        IN ValueParam VARCHAR(255),
                        IN SortParam int,
                        IN AttributeName VARCHAR(255)
                    )
                    BEGIN
                        set @AttributeNameId = (select Id from AttributeNames where Name = AttributeName limit 1);
                                    IF EXISTS(SELECT 1 FROM `AttributeValues` WHERE Value = ValueParam AND AttributeNameId = @AttributeNameId) Then
                                               UPDATE `AttributeValues` SET `Sort`= SortParam WHERE Value = ValueParam AND AttributeNameId = @AttributeNameId;
                                    ELSE
                                        INSERT INTO `AttributeValues` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `AttributeNameId`, `Value`, `CreatedById`, `Sort`)
                                VALUES(uuid(), '0', curdate(), curdate(), @AttributeNameId, ValueParam, '1', SortParam);
                                    END IF;
                                    END $$
                    DELIMITER; ");

            productsBuilder.AppendLine(@"DELIMITER $$
            DROP PROCEDURE IF EXISTS `InsertCategories`$$
            CREATE PROCEDURE InsertCategories(
                IN CategoryName VARCHAR(255)
            )
            BEGIN
                IF NOT EXISTS (SELECT 1 FROM Categories WHERE Name=CategoryName) Then
		            INSERT INTO `Categories` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `Name`, `CreatedById`) 
			            VALUES (uuid(), '0', curdate(), curdate(), CategoryName, '1');
                END IF;
            END $$
            DELIMITER ;");


            productsBuilder.AppendLine(@"DELIMITER $$
            DROP PROCEDURE IF EXISTS `InsertCategoryAttributes`$$
            CREATE PROCEDURE InsertCategoryAttributes(
	            IN CategoryName VARCHAR(255),
                IN AttributeName VARCHAR(255),
                IN IsEditionAttribute bool
            )
            BEGIN
	            set @CategoryId=(select Id from Categories where Name = CategoryName limit 1);
                set @AttributeNameId=(select Id from AttributeNames where `Name` = AttributeName limit 1);
                IF NOT EXISTS (SELECT 1 FROM CategoryAttributes WHERE CategoryId=@CategoryId AND AttributeNameId=@AttributeNameId) Then
		            select @AttributeNameId;
		            INSERT INTO `CategoryAttributes` (`ReferenceId`, `IsDeleted`, `CreatedDate`, `UpdatedDate`, `CategoryId`, `AttributeNameId`, `IsEditionAttribute`) 
			            VALUES (uuid(), '0', curdate(), curdate(), @CategoryId, @AttributeNameId , IsEditionAttribute); 
                END IF;
            END $$
            DELIMITER ;");

            #endregion

            string currentDirectory = $"{ Directory.GetCurrentDirectory()}\\Files\\Input";

            string brandFullPath = Directory.GetFiles(currentDirectory, @"Brand.txt", SearchOption.AllDirectories)[0];
            var brands = ReadStringFile(brandFullPath);

            foreach (var brand in brands)
                productsBuilder.AppendLine($"call InsertBrands('{brand.Name.Trim()}');");

            

            FileInfo[] fileArray = new DirectoryInfo("Files/Input/AttributesNamesValues/").GetFiles("*.txt");

            int attValueId = 1;
            foreach (var file in fileArray)
            {
                var attributeName = file.Name.Replace(".txt", string.Empty).Trim();
                // insert attribute name
                productsBuilder.AppendLine($"call InsertAttributeNames('{attributeName}');");

                // insert attribute values
                var attributesValues = ReadStringFile(file.FullName);
                foreach (var attributeValue in attributesValues)
                {
                    productsBuilder.AppendLine($"call InsertAttributeValues('{attributeValue.Name.Trim()}','{attributeValue.Sort}','{attributeName}');");
                    attValueId++;
                }
            }


            string categoryFullPath = Directory.GetFiles(currentDirectory, @"Category.json", SearchOption.AllDirectories)[0];
            var categories = ReadJsonFile(categoryFullPath);

            foreach (var category in categories)
            {
                // insert category
                productsBuilder.AppendLine($"call InsertCategories('{category.Name.Trim()}');");

                // insert category Attributes
                foreach (var categoryMandatoryAttributeName in category.MandatoryAttributes)
                    productsBuilder.AppendLine($"call InsertCategoryAttributes('{category.Name}','{categoryMandatoryAttributeName.Trim()}',true);");
                foreach (var categoryOptionalAttributeName in category.OptionalAttributes)
                    productsBuilder.AppendLine($"call InsertCategoryAttributes('{category.Name}','{categoryOptionalAttributeName.Trim()}',false);");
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
