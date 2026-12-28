-- 1. 當月到店總人數
select sum(ActualPartySize) as '當月到店總人數' from Reservations
where StoreID = 1 and Year(SeatedAt) = Year(GETDATE()) and MONTH(SeatedAt) = Month(GETDATE()) and Day(SeatedAt) < Day(GETDATE())

-- 2. 計算 該年 每個月 來客總數
select Month(SeatedAt) as N'月份', sum(ActualPartySize) as N'來客總數'
from Reservations
where StoreID = 1 and Year(SeatedAt) = '2026'
group by Month(SeatedAt)
order by Month(SeatedAt)

-- 3. 計算 該年(包含)回推五年 每一季 來客總數
select Year(SeatedAt) as year,DATEPART(QUARTER,SeatedAt) as quater, sum(ActualPartySize) as total from Reservations
where StoreID=1 and YEAR(SeatedAt) between 2026-4 and 2026
group by Year(SeatedAt) ,DATEPART(QUARTER,SeatedAt)
order by Year(SeatedAt), DATEPART(QUARTER,SeatedAt)

-- 4. 計算 每小時 來客數
select  CAST(SeatedAt as date)as date ,DATEPART(HOUR,SeatedAt) as hour, sum(ActualPartySize) as total from Reservations
where StoreID=1 and SeatedAt is not null
group by  CAST(SeatedAt as date) ,DATEPART(HOUR,SeatedAt)
order by  CAST(SeatedAt as date),DATEPART(HOUR,SeatedAt)


