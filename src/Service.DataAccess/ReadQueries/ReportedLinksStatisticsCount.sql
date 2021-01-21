Set @From = {0};
Set @To = {1};
Set @SpecificationReferenceId = {2};
Set @Status = {3};
Set @LinkReferenceId = {4};
Set @CreatedBy = {5};
Set @ProviderName = {6};
Set @ActivityIds = (SELECT Id FROM LinkActivities WHERE CreatedDate >= @From AND CreatedDate<= @To Limit 1);
Set @ProductName = {7};
Set @BrandName = {8};
Set @CategoryName = {9};

SELECT count(*) as count from
(
	SELECT linAc.ReferenceId
	FROM LinkActivities linAc
	inner join Links link  on link.Id = linAc.LinkId
    inner join Users user on user.Id = link.CreatedById
	inner join Specifications spec on spec.Id = link.SpecificationId
    inner join Editions ed on ed.Id = spec.EditionId 
	inner join Products prod on prod.Id = ed.ProductId 
	inner join Brands brd on brd.Id = prod.BrandId
	inner join Categories cat on cat.Id = prod.CategoryId
    inner join Providers prov on prov.Id = link.ProviderId
    WHERE 
    linAc.LinkId NOT IN (SELECT Id FROM Links WHERE (IsDeleted AND UpdatedDate >= @From) or (IsReported AND UpdatedDate >= @From)) 
    AND (link.ReferenceId = @LinkReferenceId OR @LinkReferenceId is null) 
    AND (user.FullName = @CreatedBy OR @CreatedBy is null) 
    AND (prov.Name = @ProviderName OR @ProviderName is null) 
    AND (spec.ReferenceId = @SpecificationReferenceId OR @SpecificationReferenceId is null) 
    And linAc.Id >= @ActivityIds 
    And (@Status is null OR linAc.Status=@Status) 
    And (@SpecificationReferenceId IS NOT null OR Status != 1) 
    And (Status != 5) And (Status != 7)
	AND (prod.Name = @ProductName OR @ProductName is null) 
	AND (brd.Name = @BrandName OR @BrandName is null) 
	AND (cat.Name = @CategoryName OR @CategoryName is null) 
	GROUP BY linAc.LinkId, spec.Name
) count