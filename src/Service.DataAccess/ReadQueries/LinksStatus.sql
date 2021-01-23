SELECT IFNULL(a.lastStatus,0) as Status, COUNT(*) as COUNT From 
(

	SELECT Id, ProviderId, NextTime, URL, 
	(Select Status From LinkActivities la WHERE la.LinkId = l.Id ORDER by la.CreatedDate DESC LIMIT 1 ) lastStatus
	FROM Links l
	Where IsDeleted = 0 {0}

) a
GROUP by lastStatus
ORDER by lastStatus