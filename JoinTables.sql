SELECT * FROM mobilityinteltest.Products prod inner join Editions edi on prod.Id = edi.ProductId
inner join Specifications spec on edi.Id = spec.EditionId
where prod.Id=1;