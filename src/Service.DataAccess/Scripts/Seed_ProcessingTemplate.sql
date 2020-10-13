DELETE FROM ProcessingTemplate WHERE Id = 13;
INSERT INTO ProcessingTemplate
(`Id`,`ReferenceId`,`IsDeleted`,`CreatedDate`,`UpdatedDate`,`ProviderId`,`Sort`,`StartText`,`EndText`,`PriceExpressions`)
Values(13, UUID(), 0, curdate(), curdate(), 1, 2, "a-size-medium a-color-price priceBlockDealPriceString" , "</span>", "\\d+\\.\\d\\d");


SELECT * FROM ProcessingTemplate ;