SELECT concat('DROP TABLE IF EXISTS `', table_name, '`;')
FROM information_schema.tables
WHERE table_schema = 'mobilityintel';

-----------------------------------------------------------------------

SET FOREIGN_KEY_CHECKS=0;
DROP TABLE IF EXISTS `__efmigrationshistory`;
DROP TABLE IF EXISTS `attributenames`;
DROP TABLE IF EXISTS `attributevalues`;
DROP TABLE IF EXISTS `branddaily`;
DROP TABLE IF EXISTS `brandhourly`;
DROP TABLE IF EXISTS `brands`;
DROP TABLE IF EXISTS `businesses`;
DROP TABLE IF EXISTS `categories`;
DROP TABLE IF EXISTS `categoryattributes`;
DROP TABLE IF EXISTS `editionattribute`;
DROP TABLE IF EXISTS `editiondaily`;
DROP TABLE IF EXISTS `editionhourly`;
DROP TABLE IF EXISTS `editionmonthly`;
DROP TABLE IF EXISTS `editions`;
DROP TABLE IF EXISTS `linkactivities`;
DROP TABLE IF EXISTS `links`;
DROP TABLE IF EXISTS `markets`;
DROP TABLE IF EXISTS `products`;
DROP TABLE IF EXISTS `providers`;
DROP TABLE IF EXISTS `rawprices`;
DROP TABLE IF EXISTS `specificationattribute`;
DROP TABLE IF EXISTS `specificationdaily`;
DROP TABLE IF EXISTS `specificationhourly`;
DROP TABLE IF EXISTS `specificationmonthly`;
DROP TABLE IF EXISTS `specifications`;
DROP TABLE IF EXISTS `users`;
DROP TABLE IF EXISTS `watchlisteditions`;
DROP TABLE IF EXISTS `watchlists`;
SET FOREIGN_KEY_CHECKS=1;


-------------------------------------------------------
delete  from `mobilityintel`.`products`;
delete  from `mobilityintel`.`editions`;
delete  from `mobilityintel`.`specifications`;
delete  from `mobilityintel`.`EditionHourly`;
delete  from `mobilityintel`.`EditionDaily`;
