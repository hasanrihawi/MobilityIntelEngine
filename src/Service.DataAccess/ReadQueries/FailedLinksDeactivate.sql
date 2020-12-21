UPDATE LOW_PRIORITY Links l
SET l.IsActive = l.IsActive
WHERE l.Id NOT IN 
(
  SELECT DISTINCT la.LinkId
  FROM LinkActivities la 
  WHERE la.CreatedDate > SUBDATE(NOW(),INTERVAL {0} DAY) AND la.Status = 1

) AND l.IsDeleted = FALSE AND l.IsActive = TRUE AND  l.IsReported = FALSE AND l.CreatedDate < SUBDATE(NOW(),INTERVAL {0} DAY) ;