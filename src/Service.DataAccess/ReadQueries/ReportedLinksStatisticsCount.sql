Set @From = {0};
Set @To = {1};
Set @SpecificationReferenceId = {2};
Set @Status = {3};
Set @LinkReferenceId = {4};
Set @CreatedBy = {5};
Set @ProviderName = {6};


Set @ActivityIds = (SELECT Id FROM LinkActivities WHERE CreatedDate >= @From AND CreatedDate<= @To Limit 1);

SELECT count(*) as count from
(
	SELECT linAc.ReferenceId
	FROM LinkActivities linAc
	inner join Links link  on link.Id = linAc.LinkId
    inner join Users user on user.Id = link.CreatedById
	inner join Specifications spec on spec.Id = link.SpecificationId
    inner join Providers prov on prov.Id = link.ProviderId
    WHERE linAc.LinkId NOT IN (SELECT Id FROM Links WHERE IsDeleted = true AND UpdatedDate >= @From) 
    AND (spec.ReferenceId = @SpecificationReferenceId OR @SpecificationReferenceId is null) 
    And linAc.Id >= @ActivityIds 
    And (@SpecificationReferenceId IS NOT null OR Status != 1) 
    And (Status != 5) And (Status != 7)
    AND (link.ReferenceId = @LinkReferenceId OR @LinkReferenceId is null) 
    AND (user.FullName = @CreatedBy OR @CreatedBy is null) 
    AND (prov.Name = @ProviderName OR @ProviderName is null) 
    And (@Status is null OR linAc.Status=@Status) 
	GROUP BY linAc.LinkId, spec.Name
) count