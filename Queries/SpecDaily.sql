Set @num = 0;
Set @From = STR_TO_DATE("2020-9-3",'%Y-%m-%d');
Set @To = STR_TO_DATE("2020-9-5",'%Y-%m-%d');

Set @MarketStartAt = (SELECT Hour(OpenAt) FROM Markets limit 1);
Set @MarketCloseAt = (SELECT Hour(CloseAt) FROM Markets limit 1);

SELECT  m.id SpecificationId, m.EditionId EditionId, Year(m.date) Year, Month(m.date) Month, Day(m.date) Day, ifnull(Avg(Price),0) Avg, 
ifnull((
	SELECT Min(AVG) FROM (
				SELECT AVG(Price) AVG
				From RawPrices rp 
				where DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d")  =  DATE_FORMAT(m.date,"%Y-%m-%d") 
					And m.Id = rp.SpecificationId
					And  Hour(rp.CreatedDate) >= @MarketStartAt AND Hour(rp.CreatedDate) <= @MarketCloseAt
				Group By DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d %H")
            ) c

),0) Min, 
ifnull((
	SELECT Max(AVG) FROM (
				SELECT AVG(Price) AVG
				From RawPrices rp 
				where DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d")  =  DATE_FORMAT(m.date,"%Y-%m-%d") 
					And m.Id = rp.SpecificationId
					And  Hour(rp.CreatedDate) >= @MarketStartAt AND Hour(rp.CreatedDate) <= @MarketCloseAt
				Group By DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d %H")
            ) c

),0) Max,
ifnull((
    SELECT AVG(Price)
    From RawPrices rp 
    where DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d")  =  DATE_FORMAT(m.date,"%Y-%m-%d") 
		And m.Id = rp.SpecificationId  
        And  Hour(rp.CreatedDate) >= @MarketStartAt
    Group By DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d %H")
    Order by DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d %H")
    Limit 1
),0) Open,

ifnull((
    SELECT AVG(Price)
    From RawPrices rp 
    where DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d")  =  DATE_FORMAT(m.date,"%Y-%m-%d") 
		And m.Id = rp.SpecificationId  
        And  Hour(rp.CreatedDate) >= @MarketStartAt AND Hour(rp.CreatedDate) <= @MarketCloseAt
    Group By DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d %H")
    Order by DATE_FORMAT(rp.CreatedDate,"%Y-%m-%d %H") Desc
    Limit 1
),0) Close

FROM 
(
	with digit as (
		select 0 as d union all 
		select 1 union all select 2 union all select 3 union all
		select 4 union all select 5 union all select 6 union all
		select 7 union all select 8 union all select 9 
		),
		calendar as (
			select DATE_ADD(@From,INTERVAL  @num:=@num + 1 Day) date
			from digit a
				cross join
				digit b
				cross join
				digit c
				cross join
				digit d
				WHERE DATE_ADD(@From, INTERVAL  @num + 1 Day) < DATE_ADD(@To, INTERVAL 1 second)
                 
			order by 1
		)
		SELECT s.id, s.EditionId, Year(calendar.date), Month(calendar.date), Day(calendar.date), calendar.date
		From calendar 
		cross join Specifications s
		Group By Year(calendar.date), Month(calendar.date), Day(calendar.date), calendar.date, s.id , s.EditionId
) as  m left join RawPrices as  r  on DATE_FORMAT(r.CreatedDate,"%Y-%m-%d") =  DATE_FORMAT(m.date,"%Y-%m-%d") and m.id = r.SpecificationId
GROUP BY Year(m.date), Month(m.date), Day(m.date), m.id, m.EditionId;
