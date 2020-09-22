Set @num = 0;
Set @From = STR_TO_DATE("2020-9-16 17",'%Y-%m-%d %H');
Set @To = STR_TO_DATE("2020-9-16 18",'%Y-%m-%d %H');

Set @MarketStartAt = (SELECT Hour(OpenAt) FROM Markets limit 1);
Set @MarketCloseAt = (SELECT Hour(CloseAt) FROM Markets limit 1);


SELECT  m.id SpecificationId, m.EditionId,  m.Year, m.Month, m.Day, m.Hour, ifnull(Avg(Price),0) Avg, Count(*) Count,
ifnull((
	SELECT Avg(sh.AveragePrice)  
    FROM SpecificationHourly sh 
    WHERE sh.SpecificationId = m.id 
	AND DATE_FORMAT(sh.TimeFrame,"%Y-%m-%d")  = DATE_FORMAT(m.date,"%Y-%m-%d")  AND Hour(sh.TimeFrame) = @MarketStartAt
),0) Open # First price 
,ifnull((
	SELECT Max(sh.AveragePrice)
    FROM SpecificationHourly sh 
    WHERE sh.SpecificationId = m.id 
	AND DATE_FORMAT(sh.TimeFrame,"%Y-%m-%d")  = DATE_FORMAT(m.date,"%Y-%m-%d")

),0) Max,
ifnull((
	SELECT Min(sh.AveragePrice)
    FROM SpecificationHourly sh 
    WHERE sh.SpecificationId = m.id 
	AND DATE_FORMAT(sh.TimeFrame,"%Y-%m-%d")  = DATE_FORMAT(m.date,"%Y-%m-%d")
),0) Min

FROM 
(
	with digit as (
		select 0 as d union all 
		select 1 union all select 2 union all select 3 union all
		select 4 union all select 5 union all select 6 union all
		select 7 union all select 8 union all select 9 
		),
		calendar as (
			select DATE_ADD(@From, INTERVAL  @num:=@num + 1 HOUR) date
			from digit a
				cross join
				digit b
				cross join
				digit c
				cross join
				digit d
				WHERE DATE_ADD(@From, INTERVAL  @num + 1 HOUR) < DATE_ADD(@To, INTERVAL 1 second)
                
			order by 1
		)
		SELECT s.id,s.EditionId, Year(calendar.date) Year, Month(calendar.date) Month, Day(calendar.date) Day, Hour(calendar.date) Hour, calendar.date, DATE_FORMAT(calendar.date,"%Y-%m-%d %H") DateWithHour
		From calendar 
		cross join Specifications s
		Group By Year(calendar.date), Month(calendar.date), Day(calendar.date), Hour(calendar.date),calendar.date, s.id , s.EditionId
) as  m left join RawPrices as  r  on DATE_FORMAT(r.CreatedDate,"%Y-%m-%d %H") =  m.DateWithHour and m.id = r.SpecificationId
Where m.Hour >= @MarketStartAt And m.Hour <= @MarketCloseAt  and m.EditionId = 2
GROUP BY m.Year, m.Month, m.Day, m.Hour, m.id, m.EditionId;

