Set @num = 0;
Set @From = STR_TO_DATE("2020-7-1",'%Y-%m-%d');
Set @To = STR_TO_DATE("2020-9-1",'%Y-%m-%d');

SELECT  m.id SpecificationId, m.EditionId EditionId, Year(m.date) Year, Month(m.date) Month,  ifnull(Avg(Price),0) Avg, Count(*) count
FROM 
(
	with digit as (
		select 0 as d union all 
		select 1 union all select 2 union all select 3 union all
		select 4 union all select 5 union all select 6 
		),
		calendar as (
			select DATE_ADD(@From,INTERVAL  @num:=@num + 1 Month) date
			from digit a
				cross join
				digit b
				cross join
				digit c
				WHERE DATE_ADD(@From, INTERVAL  @num + 1 Month) < DATE_ADD(@To, INTERVAL 1 second)
                 
			order by 1
		)
		SELECT s.id, s.EditionId,Year(calendar.date), Month(calendar.date), calendar.date
		From calendar 
		cross join Specifications s
		Group By Year(calendar.date), Month(calendar.date), calendar.date, s.id, s.EditionId
) as  m left join RawPrices as  r  on DATE_FORMAT(r.CreatedDate,"%Y-%m") =  DATE_FORMAT(m.date,"%Y-%m") and m.id = r.SpecificationId
GROUP BY Year(m.date), Month(m.date),  m.id;
