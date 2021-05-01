Set @num = 0;
Set @From = {0};
Set @To = {1};

Set @MarketStartAt = (SELECT Hour(OpenAt) FROM Markets limit 1);
Set @MarketCloseAt = (SELECT Hour(CloseAt) FROM Markets limit 1);

Set @StartId = (SELECT MIN(Id) FROM RawPrices WHERE Date(CreatedDate) >= Date(@From));

SELECT   m.Id BrandId,  Year(m.date) Year, Month(m.date) Month, Day(m.date) Day, Hour(m.date) Hour,
ifnull((
		Select AVG(Price)
		From RawPrices as  r 
		Inner JOIN Specifications AS spc on r.SpecificationId = spc.id
		Inner Join Editions e on e.Id = spc.EditionId
		Inner Join Products p on p.Id = e.ProductId
		Where DATE_FORMAT(r.CreatedDate,"%Y-%m-%d %H") =  DATE_FORMAT(m.date,"%Y-%m-%d %H") 
        And m.Id = p.brandId AND  r.id > @StartId
    
    LIMIT 1
),0) as AVG,
ifnull((
		Select AVG(Price)
		From RawPrices as  r 
		Inner JOIN Specifications AS spc on r.SpecificationId = spc.id
		Inner Join Editions e on e.Id = spc.EditionId
		Inner Join Products p on p.Id = e.ProductId
		Where DATE_FORMAT(r.CreatedDate,"%Y-%m-%d") =  DATE_FORMAT(m.date,"%Y-%m-%d") and hour(r.CreatedDate) = @MarketStartAt
        And m.Id = p.brandId AND  r.id > @StartId
    
    LIMIT 1
),0) as Open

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
		SELECT b.Id, Year(calendar.date), Month(calendar.date), Day(calendar.date), Hour(calendar.date), calendar.date
		From calendar 
		cross join Brands b
		Group By Year(calendar.date), Month(calendar.date), Day(calendar.date), Hour(calendar.date),calendar.date, b.Id
) as  m

Where Hour(m.date) >= @MarketStartAt And Hour(m.date) <= @MarketCloseAt
ORDER BY m.date, m.Id