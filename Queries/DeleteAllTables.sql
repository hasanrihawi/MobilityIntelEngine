SELECT concat('DROP TABLE IF EXISTS `', table_name, '`;')
FROM information_schema.tables
WHERE table_schema = 'mobilityintedbcluster';

-----------------------------------------------------------------------

SET FOREIGN_KEY_CHECKS=0;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`__EFMigrationsHistory`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`AttributeNames`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`AttributeValues`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`BrandDaily`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`BrandHourly`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Brands`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Businesses`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Categories`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`CategoryAttributes`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`EditionAttribute`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`EditionDaily`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`EditionHourly`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`EditionMonthly`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Editions`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`LinkActivities`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Links`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Markets`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Products`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Providers`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Rawprices`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`SpecificationAttribute`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`SpecificationDaily`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`SpecificationHourly`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`SpecificationMonthly`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Specifications`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Users`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`WatchlistEditions`;
DROP TABLE IF EXISTS `mobilityintedbcluster`.`Watchlists`;
SET FOREIGN_KEY_CHECKS=1;


-------------------------------------------------------

delete  from `mobilityintedbcluster`.`Products`;
delete  from `mobilityintedbcluster`.`Editions`;
delete  from `mobilityintedbcluster`.`Specifications`;
delete  from `mobilityintedbcluster`.`EditionHourly`;
delete  from `mobilityintedbcluster`.`EditionDaily`;


-- Clean seed data
-------------------------------------------------------
DELETE FROM Brands;
DELETE FROM AttributeNames;
DELETE FROM AttributeValues;
DELETE FROM Categories;
DELETE FROM CategoryAttributes;
