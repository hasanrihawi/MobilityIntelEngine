Set @From = {0};
Set @To = {1};
Set @SpecificationReferenceId = {2};

Set @ActivityIds = (SELECT Id FROM LinkActivities WHERE CreatedDate >= @From AND CreatedDate<= @To Limit 1);

SELECT count(*) as count from
(
	SELECT linAc.ReferenceId
	FROM LinkActivities linAc
	inner join Links link  on link.Id = linAc.LinkId
	inner join Specifications spec on spec.Id = link.SpecificationId
    WHERE linAc.LinkId NOT IN (SELECT Id FROM Links WHERE IsDeleted = true AND UpdatedDate >= @From) AND (spec.ReferenceId = @SpecificationReferenceId OR @SpecificationReferenceId is null) And linAc.Id >= @ActivityIds And (@SpecificationReferenceId IS NOT null OR Status != 1) And (Status != 5) And (Status != 7)
	GROUP BY linAc.LinkId, spec.Name
) count

