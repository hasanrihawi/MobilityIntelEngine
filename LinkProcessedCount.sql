SELECT link.id, Provider.id, COUNT(*)
FROM LinkActivities activity
INNER join Links link on link.id = activity.LinkId
INNER Join Providers Provider on link.ProviderId = Provider.id
WHERE Year(activity.CreatedDate)=2020 AND MONTH(activity.CreatedDate)=9 AND Day(activity.CreatedDate) =20 -- AND HOUR(activity.CreatedDate) = 20
GROUP BY link.id,Provider.id
ORDER BY Count(*)