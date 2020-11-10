DELIMITER $$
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
                            DELIMITER ;
DELIMITER $$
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
                            DELIMITER ;
DELIMITER $$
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
                    DELIMITER; 
DELIMITER $$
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
            DELIMITER ;
DELIMITER $$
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
            DELIMITER ;
call InsertBrands('Apple');
call InsertBrands('Samsung');
call InsertBrands('LG');
call InsertBrands('SONY');
call InsertBrands('Huawei');
call InsertBrands('Google');
call InsertBrands('HP');
call InsertBrands('DELL');
call InsertBrands('LENOVO');
call InsertBrands('ASUS');
call InsertBrands('ACER');
call InsertBrands('TOSHIBA');
call InsertAttributeNames('Bluetooth');
call InsertAttributeValues('4','1','Bluetooth');
call InsertAttributeValues('4.2','2','Bluetooth');
call InsertAttributeValues('5','3','Bluetooth');
call InsertAttributeNames('Capacity');
call InsertAttributeValues('2GB','1','Capacity');
call InsertAttributeValues('4GB','2','Capacity');
call InsertAttributeValues('8GB','3','Capacity');
call InsertAttributeValues('10GB','4','Capacity');
call InsertAttributeValues('16GB','5','Capacity');
call InsertAttributeValues('32GB','6','Capacity');
call InsertAttributeValues('64GB','7','Capacity');
call InsertAttributeValues('128GB','8','Capacity');
call InsertAttributeValues('256GB','9','Capacity');
call InsertAttributeValues('512GB','10','Capacity');
call InsertAttributeValues('1TB','11','Capacity');
call InsertAttributeValues('2TB','12','Capacity');
call InsertAttributeNames('Carrier');
call InsertAttributeValues('AT&T','1','Carrier');
call InsertAttributeValues('T-Mobile','2','Carrier');
call InsertAttributeValues('Sprint','3','Carrier');
call InsertAttributeValues('Verizon','4','Carrier');
call InsertAttributeValues('Simple Mobile','5','Carrier');
call InsertAttributeValues('Cricket','6','Carrier');
call InsertAttributeValues('All Carriers','7','Carrier');
call InsertAttributeValues('GSM Carriers','8','Carrier');
call InsertAttributeValues('CDMA Carriers','9','Carrier');
call InsertAttributeValues('Carrier(N/A)','10','Carrier');
call InsertAttributeNames('Charging Case');
call InsertAttributeValues('Wireless Charging Case','1','Charging Case');
call InsertAttributeValues('Charging Case','2','Charging Case');
call InsertAttributeNames('Color');
call InsertAttributeValues('Aura Black','1','Color');
call InsertAttributeValues('Aura Glow','2','Color');
call InsertAttributeValues('Aura Red','3','Color');
call InsertAttributeValues('Black','4','Color');
call InsertAttributeValues('Black and Grey','5','Color');
call InsertAttributeValues('Black and White','6','Color');
call InsertAttributeValues('Blue','7','Color');
call InsertAttributeValues('Blue Arctic','8','Color');
call InsertAttributeValues('brown','9','Color');
call InsertAttributeValues('Coral','10','Color');
call InsertAttributeValues('Cyan','11','Color');
call InsertAttributeValues('Dazzling White','12','Color');
call InsertAttributeValues('Gold','13','Color');
call InsertAttributeValues('Gray','14','Color');
call InsertAttributeValues('Green','15','Color');
call InsertAttributeValues('Grey','16','Color');
call InsertAttributeValues('Jet Black','17','Color');
call InsertAttributeValues('lavender','18','Color');
call InsertAttributeValues('Martian Pink','19','Color');
call InsertAttributeValues('Matt Black','20','Color');
call InsertAttributeValues('Metalic Cooper','21','Color');
call InsertAttributeValues('Metallic Black','22','Color');
call InsertAttributeValues('Metallic Gray','23','Color');
call InsertAttributeValues('Metallic Gray and White','24','Color');
call InsertAttributeValues('Midnight Black','25','Color');
call InsertAttributeValues('Navy Blue','26','Color');
call InsertAttributeValues('Ocean Blue','27','Color');
call InsertAttributeValues('Orchid Gray','28','Color');
call InsertAttributeValues('Pearl White','29','Color');
call InsertAttributeValues('Perl','30','Color');
call InsertAttributeValues('Pink','31','Color');
call InsertAttributeValues('Prism Crush Black','32','Color');
call InsertAttributeValues('Prism Crush Green','33','Color');
call InsertAttributeValues('Prism Crush White','34','Color');
call InsertAttributeValues('Red','35','Color');
call InsertAttributeValues('Rose Gold','36','Color');
call InsertAttributeValues('Silver','37','Color');
call InsertAttributeValues('Smoky Blue','38','Color');
call InsertAttributeValues('Smoky Titanium','39','Color');
call InsertAttributeValues('Space Gray','40','Color');
call InsertAttributeValues('Titanium Bronze','41','Color');
call InsertAttributeValues('Titanium Green','42','Color');
call InsertAttributeValues('Vitality Blue','43','Color');
call InsertAttributeValues('White','44','Color');
call InsertAttributeValues('White/Silver','45','Color');
call InsertAttributeValues('Yellow','46','Color');
call InsertAttributeNames('Connection');
call InsertAttributeValues('Wi-Fi + Cellular','1','Connection');
call InsertAttributeValues('Wi-Fi','2','Connection');
call InsertAttributeNames('CPU');
call InsertAttributeValues('Intel Celeron','1','CPU');
call InsertAttributeValues('Intel Core2 Duo / 1.4GHz','2','CPU');
call InsertAttributeValues('Intel Core2 Duo / 1.6GHz','3','CPU');
call InsertAttributeValues('Intel Core2 Duo / 1.86GHz','4','CPU');
call InsertAttributeValues('Intel Core2 Duo / 2.0GHz','5','CPU');
call InsertAttributeValues('Intel Core2 Duo / 2.13GHz','6','CPU');
call InsertAttributeValues('Intel Core2 Duo / 2.16GHz','7','CPU');
call InsertAttributeValues('Intel Core2 Duo / 2.33GHz','8','CPU');
call InsertAttributeValues('Intel Core2 Duo / 2.4GHz','9','CPU');
call InsertAttributeValues('Intel Core2 Duo / 2.66GHz','10','CPU');
call InsertAttributeValues('Intel Core2 Duo / 2.8GHz','11','CPU');
call InsertAttributeValues('Intel Core2 Duo / 3.06GHz','12','CPU');
call InsertAttributeValues('Intel Core2 Duo / 3.33GHz','13','CPU');
call InsertAttributeValues('Intel Core I3 / 1.1GHz','14','CPU');
call InsertAttributeValues('Intel Core I3 / 3.06GHz','15','CPU');
call InsertAttributeValues('Intel Core I3 / 3.1GHz','16','CPU');
call InsertAttributeValues('Intel Core I3 / 3.2GHz','17','CPU');
call InsertAttributeValues('Intel Core I3 / 3.6GHz','18','CPU');
call InsertAttributeValues('Intel Core I5 / 1.1GHz','19','CPU');
call InsertAttributeValues('Intel Core I5 / 1.3GHz','20','CPU');
call InsertAttributeValues('Intel Core I5 / 1.4GHz','21','CPU');
call InsertAttributeValues('Intel Core I5 / 1.6GHz','22','CPU');
call InsertAttributeValues('Intel Core I5 / 1.7GHz','23','CPU');
call InsertAttributeValues('Intel Core I5 / 1.8GHz','24','CPU');
call InsertAttributeValues('Intel Core I5 / 2.0GHz','25','CPU');
call InsertAttributeValues('Intel Core I5 / 2.3GHz','26','CPU');
call InsertAttributeValues('Intel Core I5 / 2.4Hz','27','CPU');
call InsertAttributeValues('Intel Core I5 / 2.5GHz','28','CPU');
call InsertAttributeValues('Intel Core I5 / 2.53GHz','29','CPU');
call InsertAttributeValues('Intel Core I5 / 2.6GHz','30','CPU');
call InsertAttributeValues('Intel Core I5 / 2.66GHz','31','CPU');
call InsertAttributeValues('Intel Core I5 / 2.7GHz','32','CPU');
call InsertAttributeValues('Intel Core I5 / 2.8GHz','33','CPU');
call InsertAttributeValues('Intel Core I5 / 2.9GHz','34','CPU');
call InsertAttributeValues('Intel Core I5 / 3.0GHz','35','CPU');
call InsertAttributeValues('Intel Core I5 / 3.1GHz','36','CPU');
call InsertAttributeValues('Intel Core I5 / 3.2GHz','37','CPU');
call InsertAttributeValues('Intel Core I5 / 3.3GHz','38','CPU');
call InsertAttributeValues('Intel Core I5 / 3.4GHz','39','CPU');
call InsertAttributeValues('Intel Core I5 / 3.5GHz','40','CPU');
call InsertAttributeValues('Intel Core I5 / 3.6GHz','41','CPU');
call InsertAttributeValues('Intel Core I5 / 3.7GHz','42','CPU');
call InsertAttributeValues('Intel Core I5 / 3.8GHz','43','CPU');
call InsertAttributeValues('Intel Core I7 / 1.2GHz','44','CPU');
call InsertAttributeValues('Intel Core I7 / 1.7GHz','45','CPU');
call InsertAttributeValues('Intel Core I7 / 1.8GHz','46','CPU');
call InsertAttributeValues('Intel Core I7 / 2.0GHz','47','CPU');
call InsertAttributeValues('Intel Core I7 / 2.2GHz','48','CPU');
call InsertAttributeValues('Intel Core I7 / 2.3GHz','49','CPU');
call InsertAttributeValues('Intel Core I7 / 2.4GHz','50','CPU');
call InsertAttributeValues('Intel Core I7 / 2.5GHz','51','CPU');
call InsertAttributeValues('Intel Core I7 / 2.6GHz','52','CPU');
call InsertAttributeValues('Intel Core I7 / 2.66GHz','53','CPU');
call InsertAttributeValues('Intel Core I7 / 2.7GHz','54','CPU');
call InsertAttributeValues('Intel Core I7 / 2.8GHz','55','CPU');
call InsertAttributeValues('Intel Core I7 / 2.9GHz','56','CPU');
call InsertAttributeValues('Intel Core I7 / 2.93GHz','57','CPU');
call InsertAttributeValues('Intel Core I7 / 3.0GHz','58','CPU');
call InsertAttributeValues('Intel Core I7 / 3.1GHz','59','CPU');
call InsertAttributeValues('Intel Core I7 / 3.2GHz','60','CPU');
call InsertAttributeValues('Intel Core I7 / 3.3GHz','61','CPU');
call InsertAttributeValues('Intel Core I7 / 3.4GHz','62','CPU');
call InsertAttributeValues('Intel Core I7 / 3.5GHz','63','CPU');
call InsertAttributeValues('Intel Core I7 / 3.6GHz','64','CPU');
call InsertAttributeValues('Intel Core I7 / 3.8GHz','65','CPU');
call InsertAttributeValues('Intel Core I7 / 4.0GHz','66','CPU');
call InsertAttributeValues('Intel Core I7 / 4.2GHz','67','CPU');
call InsertAttributeValues('Intel Core I9 / 2.3GHz','68','CPU');
call InsertAttributeValues('Intel Core I9 / 2.4GHz','69','CPU');
call InsertAttributeValues('Intel Core I9 / 2.9GHz','70','CPU');
call InsertAttributeValues('Intel Core I9 / 3.1GHz','71','CPU');
call InsertAttributeValues('Intel Core I9 / 3.3GHz','72','CPU');
call InsertAttributeValues('Intel Core I9 / 3.6GHz','73','CPU');
call InsertAttributeValues('Intel Core I9 / 3.8GHz','74','CPU');
call InsertAttributeValues('AMD Ryzen 3','75','CPU');
call InsertAttributeValues('AMD Ryzen 5','76','CPU');
call InsertAttributeValues('AMD Ryzen 7','77','CPU');
call InsertAttributeValues('AMD Ryzen 9','78','CPU');
call InsertAttributeValues('AMD A6','79','CPU');
call InsertAttributeValues('AMD A8','80','CPU');
call InsertAttributeValues('AMD A9','81','CPU');
call InsertAttributeValues('AMD A10','82','CPU');
call InsertAttributeValues('Intel Xeon / 3.2GHz','83','CPU');
call InsertAttributeValues('Intel Xeon 8-Cores / 3.2GHz','84','CPU');
call InsertAttributeValues('Intel Xeon 10-Cores / 3.0GHz','85','CPU');
call InsertAttributeValues('Intel Xeon 14-Cores / 2.5GHz','86','CPU');
call InsertAttributeValues('Intel Xeon 18-Cores / 2.3GHz','87','CPU');
call InsertAttributeNames('Gen');
call InsertAttributeValues('1st','1','Gen');
call InsertAttributeValues('2nd','2','Gen');
call InsertAttributeValues('3rd','3','Gen');
call InsertAttributeValues('4th','4','Gen');
call InsertAttributeValues('5th','5','Gen');
call InsertAttributeValues('6th','6','Gen');
call InsertAttributeValues('7th','7','Gen');
call InsertAttributeValues('8th','8','Gen');
call InsertAttributeValues('9th','9','Gen');
call InsertAttributeValues('10th','10','Gen');
call InsertAttributeValues('Gen(N/A)','11','Gen');
call InsertAttributeNames('GPS');
call InsertAttributeValues('GPS','1','GPS');
call InsertAttributeValues('Without GPS','2','GPS');
call InsertAttributeNames('Grade');
call InsertAttributeValues('A','1','Grade');
call InsertAttributeValues('B','2','Grade');
call InsertAttributeValues('C','3','Grade');
call InsertAttributeValues('D','4','Grade');
call InsertAttributeValues('F','5','Grade');
call InsertAttributeValues('New','6','Grade');
call InsertAttributeValues('Used','7','Grade');
call InsertAttributeNames('Graphic');
call InsertAttributeValues('Shared','1','Graphic');
call InsertAttributeValues('256MB','2','Graphic');
call InsertAttributeValues('384MB','2','Graphic');
call InsertAttributeValues('512MB','3','Graphic');
call InsertAttributeValues('750MB','4','Graphic');
call InsertAttributeValues('1GB','4','Graphic');
call InsertAttributeValues('2GB','5','Graphic');
call InsertAttributeValues('3GB','6','Graphic');
call InsertAttributeValues('4GB','7','Graphic');
call InsertAttributeValues('6GB','8','Graphic');
call InsertAttributeValues('8GB','9','Graphic');
call InsertAttributeValues('16GB','10','Graphic');
call InsertAttributeValues('32GB','11','Graphic');
call InsertAttributeNames('HDD');
call InsertAttributeValues('320GB SATA','1','HDD');
call InsertAttributeValues('500GB SATA','2','HDD');
call InsertAttributeValues('1TB SATA','3','HDD');
call InsertAttributeValues('1.5TB SATA','4','HDD');
call InsertAttributeValues('2TB SATA','5','HDD');
call InsertAttributeValues('3TB SATA','6','HDD');
call InsertAttributeValues('4TB SATA','7','HDD');
call InsertAttributeValues('128GB SSD','8','HDD');
call InsertAttributeValues('256GB SSD','9','HDD');
call InsertAttributeValues('512 SSD','10','HDD');
call InsertAttributeValues('1TB SSD','11','HDD');
call InsertAttributeValues('2TB SSD','12','HDD');
call InsertAttributeValues('4TB SSD','13','HDD');
call InsertAttributeNames('Memory');
call InsertAttributeValues('2GB','1','Memory');
call InsertAttributeValues('3GB','2','Memory');
call InsertAttributeValues('4GB','3','Memory');
call InsertAttributeValues('6GB','4','Memory');
call InsertAttributeValues('8GB','5','Memory');
call InsertAttributeValues('12GB','6','Memory');
call InsertAttributeValues('16GB','7','Memory');
call InsertAttributeValues('24GB','8','Memory');
call InsertAttributeValues('32GB','9','Memory');
call InsertAttributeValues('64GB','10','Memory');
call InsertAttributeValues('128GB','11','Memory');
call InsertAttributeValues('256GB','12','Memory');
call InsertAttributeNames('Network Tech');
call InsertAttributeValues('1G','1','Network Tech');
call InsertAttributeValues('2G','2','Network Tech');
call InsertAttributeValues('3G','3','Network Tech');
call InsertAttributeValues('4G','4','Network Tech');
call InsertAttributeValues('5G','5','Network Tech');
call InsertAttributeValues('6G','6','Network Tech');
call InsertAttributeValues('Network Tech(N/A)','9','Network Tech');
call InsertAttributeNames('Network');
call InsertAttributeValues('Fully Unlocked','1','Network');
call InsertAttributeValues('GSM Unlocked','2','Network');
call InsertAttributeValues('CDMA Unlocked','3','Network');
call InsertAttributeValues('GSM Locked','4','Network');
call InsertAttributeValues('CDMA Locked','5','Network');
call InsertAttributeValues('GLOBAL','6','Network');
call InsertAttributeValues('Network(N/A)','7','Network');
call InsertAttributeNames('OS');
call InsertAttributeValues('macOS','1','OS');
call InsertAttributeValues('WINDOWS','2','OS');
call InsertAttributeValues('OS(N/A)','3','OS');
call InsertAttributeNames('Pen');
call InsertAttributeValues('Pen','1','Pen');
call InsertAttributeValues('S Pen','2','Pen');
call InsertAttributeValues('Pen(N/A)','3','Pen');
call InsertAttributeNames('Resolution');
call InsertAttributeValues('HD','1','Resolution');
call InsertAttributeValues('FULL HD','2','Resolution');
call InsertAttributeValues('4K','3','Resolution');
call InsertAttributeValues('8K','4','Resolution');
call InsertAttributeValues('16K','5','Resolution');
call InsertAttributeNames('Screen');
call InsertAttributeValues('11.6-In','1','Screen');
call InsertAttributeValues('13-In','2','Screen');
call InsertAttributeValues('13.3-In','3','Screen');
call InsertAttributeValues('13.4-In','4','Screen');
call InsertAttributeValues('15.4-In','5','Screen');
call InsertAttributeValues('15.6-In','6','Screen');
call InsertAttributeValues('16-In','7','Screen');
call InsertAttributeValues('17-In','8','Screen');
call InsertAttributeValues('17.3-In','9','Screen');
call InsertAttributeValues('20-In','10','Screen');
call InsertAttributeValues('21.5-In','11','Screen');
call InsertAttributeValues('24-In','12','Screen');
call InsertAttributeValues('27-In','13','Screen');
call InsertAttributeNames('Size');
call InsertAttributeValues('38mm','1','Size');
call InsertAttributeValues('40mm','2','Size');
call InsertAttributeValues('42mm','2','Size');
call InsertAttributeValues('44mm','3','Size');
call InsertAttributeNames('Spec');
call InsertAttributeValues('US','1','Spec');
call InsertAttributeValues('CHINA','2','Spec');
call InsertAttributeValues('EUROP','3','Spec');
call InsertAttributeValues('JAPAN','4','Spec');
call InsertAttributeValues('KOREA','5','Spec');
call InsertAttributeValues('Asia','6','Spec');
call InsertAttributeValues('Gulf','7','Spec');
call InsertAttributeValues('Australia','8','Spec');
call InsertAttributeValues('Canada','9','Spec');
call InsertAttributeValues('Hong Kong','10','Spec');
call InsertAttributeValues('GLOBAL','11','Spec');
call InsertAttributeNames('Storage');
call InsertAttributeValues('8GB SSD','1','Storage');
call InsertAttributeValues('16GB SSD','2','Storage');
call InsertAttributeValues('32GB SSD','3','Storage');
call InsertAttributeValues('64GB SSD','4','Storage');
call InsertAttributeValues('128GB SSD','5','Storage');
call InsertAttributeValues('40GB HDD','6','Storage');
call InsertAttributeValues('160GB HDD','7','Storage');
call InsertAttributeNames('Touch Screen');
call InsertAttributeValues('TouchScreen','1','Touch Screen');
call InsertAttributeValues('Touch Screen(N/A)','2','Touch Screen');
call InsertAttributeNames('Year');
call InsertAttributeValues('2001','1','Year');
call InsertAttributeValues('2002','2','Year');
call InsertAttributeValues('2003','3','Year');
call InsertAttributeValues('2004','4','Year');
call InsertAttributeValues('2005','5','Year');
call InsertAttributeValues('2006','6','Year');
call InsertAttributeValues('2007','7','Year');
call InsertAttributeValues('2008','8','Year');
call InsertAttributeValues('2009','9','Year');
call InsertAttributeValues('2010','10','Year');
call InsertAttributeValues('2011','11','Year');
call InsertAttributeValues('2012','12','Year');
call InsertAttributeValues('2013','13','Year');
call InsertAttributeValues('2014','14','Year');
call InsertAttributeValues('2015','15','Year');
call InsertAttributeValues('2016','16','Year');
call InsertAttributeValues('2017','17','Year');
call InsertAttributeValues('2018','18','Year');
call InsertAttributeValues('2019','19','Year');
call InsertAttributeValues('2020','20','Year');
call InsertAttributeValues('2021','21','Year');
call InsertAttributeValues('2022','22','Year');
call InsertAttributeValues('2023','23','Year');
call InsertAttributeValues('2024','24','Year');
call InsertAttributeValues('2025','25','Year');
call InsertAttributeValues('2026','26','Year');
call InsertAttributeValues('2027','27','Year');
call InsertAttributeValues('2028','28','Year');
call InsertAttributeValues('2029','29','Year');
call InsertAttributeValues('2030','30','Year');
call InsertAttributeValues('2031','31','Year');
call InsertAttributeValues('2032','32','Year');
call InsertAttributeValues('2033','33','Year');
call InsertAttributeValues('2034','34','Year');
call InsertAttributeValues('2035','35','Year');
call InsertAttributeValues('2036','36','Year');
call InsertAttributeValues('2037','37','Year');
call InsertAttributeValues('2038','38','Year');
call InsertAttributeValues('2039','39','Year');
call InsertAttributeValues('2040','40','Year');
call InsertAttributeValues('2041','41','Year');
call InsertAttributeValues('2042','42','Year');
call InsertAttributeValues('2043','43','Year');
call InsertAttributeValues('2044','44','Year');
call InsertAttributeValues('2045','45','Year');
call InsertAttributeValues('2046','46','Year');
call InsertAttributeValues('2047','47','Year');
call InsertAttributeValues('2048','48','Year');
call InsertAttributeValues('2049','49','Year');
call InsertAttributeValues('2050','50','Year');
call InsertCategories('Phone');
call InsertCategoryAttributes('Phone','Capacity',true);
call InsertCategoryAttributes('Phone','Connection',false);
call InsertCategoryAttributes('Phone','Network Tech',false);
call InsertCategoryAttributes('Phone','Spec',false);
call InsertCategoryAttributes('Phone','Pen',false);
call InsertCategoryAttributes('Phone','Year',false);
call InsertCategoryAttributes('Phone','Color',false);
call InsertCategoryAttributes('Phone','Network',false);
call InsertCategoryAttributes('Phone','Carrier',false);
call InsertCategoryAttributes('Phone','Grade',false);
call InsertCategories('Tablet');
call InsertCategoryAttributes('Tablet','Capacity',true);
call InsertCategoryAttributes('Tablet','Connection',true);
call InsertCategoryAttributes('Tablet','Network Tech',false);
call InsertCategoryAttributes('Tablet','Spec',false);
call InsertCategoryAttributes('Tablet','Pen',false);
call InsertCategoryAttributes('Tablet','Year',false);
call InsertCategoryAttributes('Tablet','Color',false);
call InsertCategoryAttributes('Tablet','Network',false);
call InsertCategoryAttributes('Tablet','Carrier',false);
call InsertCategoryAttributes('Tablet','Grade',false);
call InsertCategories('Laptop');
call InsertCategoryAttributes('Laptop','CPU',true);
call InsertCategoryAttributes('Laptop','Gen',true);
call InsertCategoryAttributes('Laptop','Screen',true);
call InsertCategoryAttributes('Laptop','Graphic',true);
call InsertCategoryAttributes('Laptop','Touch Screen',true);
call InsertCategoryAttributes('Laptop','Connection',true);
call InsertCategoryAttributes('Laptop','Network',true);
call InsertCategoryAttributes('Laptop','Spec',true);
call InsertCategoryAttributes('Laptop','OS',true);
call InsertCategoryAttributes('Laptop','Year',false);
call InsertCategoryAttributes('Laptop','Color',false);
call InsertCategoryAttributes('Laptop','Memory',false);
call InsertCategoryAttributes('Laptop','HDD',false);
call InsertCategoryAttributes('Laptop','Grade',false);
call InsertCategories('Desktop');
call InsertCategoryAttributes('Desktop','CPU',true);
call InsertCategoryAttributes('Desktop','Gen',true);
call InsertCategoryAttributes('Desktop','Screen',true);
call InsertCategoryAttributes('Desktop','Touch Screen',true);
call InsertCategoryAttributes('Desktop','Graphic',true);
call InsertCategoryAttributes('Desktop','Year',false);
call InsertCategoryAttributes('Desktop','Memory',false);
call InsertCategoryAttributes('Desktop','HDD',false);
call InsertCategoryAttributes('Desktop','Grade',false);
call InsertCategories('SmartWatch');
call InsertCategoryAttributes('SmartWatch','Capacity',true);
call InsertCategoryAttributes('SmartWatch','Size',true);
call InsertCategoryAttributes('SmartWatch','Connection',true);
call InsertCategoryAttributes('SmartWatch','GPS',true);
call InsertCategoryAttributes('SmartWatch','Spec',true);
call InsertCategoryAttributes('SmartWatch','Year',false);
call InsertCategoryAttributes('SmartWatch','Color',false);
call InsertCategoryAttributes('SmartWatch','Grade',false);
call InsertCategories('Headphone');
call InsertCategoryAttributes('Headphone','Gen',true);
call InsertCategoryAttributes('Headphone','Charging Case',true);
call InsertCategoryAttributes('Headphone','Bluetooth',false);
call InsertCategoryAttributes('Headphone','Year',false);
call InsertCategoryAttributes('Headphone','Color',false);
call InsertCategoryAttributes('Headphone','Grade',false);
call InsertCategories('TV Box');
call InsertCategoryAttributes('TV Box','Gen',true);
call InsertCategoryAttributes('TV Box','Storage',true);
call InsertCategoryAttributes('TV Box','Resolution',true);
call InsertCategoryAttributes('TV Box','Year',false);
call InsertCategoryAttributes('TV Box','Grade',false);
