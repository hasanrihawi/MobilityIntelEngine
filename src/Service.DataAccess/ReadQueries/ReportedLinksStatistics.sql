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
Set @SortBy = {10};
Set @SortDirection = {11};

SELECT link.ReferenceId as LinkReferenceId, prov.Name as ProviderName, prod.Name as ProductName, brd.Name as BrandName, cat.Name as CategoryName,
link.URL, link.IsReported, link.ReportDate, user.FullName as CreatedBy, link.IsActive, link.CreatedDate, spec.ReferenceId as SpecificationReferenceId,spec.Name as SpecificationName, 
(SELECT Count(*) FROM LinkActivities la where la.LinkId = linAc.LinkId And la.id >= @ActivityIds  ) Total,
(SELECT Count(*) FROM LinkActivities la where la.LinkId = linAc.LinkId And la.id >=@ActivityIds And Status = 1) Success,
SUM(CASE WHEN Status != 1 THEN 1 ELSE 0 END) Failed,
SUM(CASE WHEN Status = 2 THEN 1 ELSE 0 END) Failed_PriceNotFound,
SUM(CASE WHEN Status = 3 THEN 1 ELSE 0 END) Failed_PageNotFound,
SUM(CASE WHEN Status = 4 THEN 1 ELSE 0 END) Failed_PriceNotMatchRule,
SUM(CASE WHEN Status = 5 THEN 1 ELSE 0 END) Failed_LinkBlocked,
SUM(CASE WHEN Status = 6 THEN 1 ELSE 0 END) Failed_UnexpectedError,
SUM(CASE WHEN Status = 7 THEN 1 ELSE 0 END) Failed_ServerUnavailable,
(SELECT CreatedDate FROM LinkActivities la where la.LinkId = link.id And la.id >= @ActivityIds  ORDER BY la.CreatedDate desc Limit 1) LastActivityDate,
(SELECT Status FROM LinkActivities la where la.LinkId = link.id And la.id >= @ActivityIds  ORDER BY la.CreatedDate desc Limit 1) lastActivityStatus,
linAc.Description lastActivityDescription
FROM LinkActivities linAc
inner join Links link  on link.Id = linAc.LinkId
inner join Specifications spec on spec.Id = link.SpecificationId
inner join Providers prov on prov.Id = link.ProviderId
inner join Users user on user.Id = link.CreatedById
inner join Editions ed on ed.Id = spec.EditionId 
inner join Products prod on prod.Id = ed.ProductId 
inner join Brands brd on brd.Id = prod.BrandId
inner join Categories cat on cat.Id = prod.CategoryId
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
ORDER BY
    CASE WHEN @SortDirection = 'ASC' THEN
        CASE 
           WHEN (@SortBy = 'CreatedDate' OR @SortBy is null) THEN link.CreatedDate
           WHEN @SortBy = 'SpecificationName' THEN SpecificationName 
           WHEN @SortBy = 'ProductName' THEN ProductName 
           WHEN @SortBy = 'BrandName' THEN BrandName 
           WHEN @SortBy = 'CategoryName' THEN CategoryName 
        END
    END ASC
    , CASE WHEN (@SortDirection = 'DESC' OR @SortDirection is null) THEN
        CASE 
           WHEN (@SortBy = 'CreatedDate' OR @SortBy is null) THEN link.CreatedDate
           WHEN @SortBy = 'SpecificationName' THEN SpecificationName 
           WHEN @SortBy = 'ProductName' THEN ProductName 
           WHEN @SortBy = 'BrandName' THEN BrandName 
           WHEN @SortBy = 'CategoryName' THEN CategoryName 
        END
    END DESC
Limit {12},{13}