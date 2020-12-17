Set @From = {0};
Set @To = {1};
Set @Skip = {2};
Set @Take = {3};
Set @SpecificationReferenceId = {4};
Set @Status = {5};
Set @LinkReferenceId = {6};
Set @CreatedBy = {7};
Set @ProviderName = {8};

Set @ActivityIds = (SELECT Id FROM LinkActivities WHERE CreatedDate >= @From AND CreatedDate<= @To Limit 1);

PREPARE LinksStatisticsQuery FROM '
SELECT link.ReferenceId as LinkReferenceId, prov.Name as ProviderName,
(select prod.Name from Editions ed inner join Products prod on prod.Id = ed.ProductId where ed.Id = spec.EditionId limit 1) productName,
(select brd.Name from  Editions ed inner join Products prod on prod.Id = ed.ProductId inner join Brands brd on brd.Id = prod.BrandId where ed.Id = spec.EditionId limit 1) brandName,
(select categ.Name from  Editions ed inner join Products prod on prod.Id = ed.ProductId inner join Categories categ on categ.Id = prod.CategoryId where ed.Id = spec.EditionId limit 1) categoryName
, link.URL, link.IsReported, link.ReportDate, user.FullName as CreatedBy, link.IsActive, link.CreatedDate, spec.ReferenceId as SpecificationReferenceId,spec.Name as SpecificationName, 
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
WHERE 
linAc.LinkId NOT IN (SELECT Id FROM Links WHERE IsDeleted = true AND UpdatedDate >= ?) 
AND (link.ReferenceId = ? OR ? is null) 
AND (user.FullName = ? OR ? is null) 
AND (prov.Name = ? OR ? is null) 
AND (spec.ReferenceId = ? OR ? is null) 
And linAc.Id >= ? 
And (? is null OR linAc.Status=?) 
And (? IS NOT null OR Status != 1) 
And (Status != 5) And (Status != 7)
GROUP BY linAc.LinkId, spec.Name
ORDER BY Failed DESC
Limit ?,?';
EXECUTE LinksStatisticsQuery USING @From,@LinkReferenceId,@LinkReferenceId,@CreatedBy,@CreatedBy,@ProviderName,@ProviderName,@SpecificationReferenceId,@SpecificationReferenceId,@ActivityIds,@Status,@Status,@SpecificationReferenceId ,@Skip, @Take;