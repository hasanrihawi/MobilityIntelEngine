SELECT activity.Status, Provider.id, COUNT(*)
FROM LinkActivities activity
inner join Links link on link.id = activity.LinkId
inner Join Providers Provider on link.ProviderId = Provider.id
WHERE Year(activity.CreatedDate)=2020 AND MONTH(activity.CreatedDate)=9 AND Day(activity.CreatedDate) = 23 -- AND HOUR(activity.CreatedDate) = 20
GROUP BY activity.Status, Provider.id
ORDER BY activity.Status, Provider.id;