Set @SessionId = uuid();

Update Links Set
BookSessionId = @SessionId,
OriginalNextTime = NextTime,
NextTime = DATE_ADD(NOW(), INTERVAL {0} minute)
WHERE IsDeleted = 0 And IsActive=1 And NextTime <= NOW() AND ProviderId NOT IN ({2})
order by NextTime
LIMIT {1};

SELECT * FROM Links lnk
Where BookSessionId = @SessionId;