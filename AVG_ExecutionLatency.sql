SELECT avg (ExecutionLatency) 
FROM LinkActivities activity
WHERE ExecutionLatency > 0 AND Year(activity.CreatedDate)=2020 AND MONTH(activity.CreatedDate)=9 AND Day(activity.CreatedDate) = 22;
