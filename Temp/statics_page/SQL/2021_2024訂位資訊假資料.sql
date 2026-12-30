USE project;

SET NOCOUNT ON;
SET XACT_ABORT ON;
SET DATEFIRST 1;

DECLARE @Date date = '2021-01-01';
DECLARE @EndDate date = '2024-12-31';

DECLARE @StoreID int;
DECLARE @DailyCount int;
DECLARE @PartySize int;
DECLARE @ActualPartySize int;
DECLARE @SeatedAt datetime2;
DECLARE @YearFactor decimal(5,2);
DECLARE @MonthFactor decimal(5,2);
DECLARE @ArrivalRate decimal(5,2);
DECLARE @Random float;
DECLARE @Minute int;
DECLARE @i int;

-- 避免重複生成資料
IF EXISTS
(
    SELECT 1
    FROM Reservations
    WHERE StoreID IN (1, 2)
      AND SeatedAt >= @Date
      AND SeatedAt < DATEADD(DAY, 1, @EndDate)
)
BEGIN
    THROW 50001, N'此期間已有資料，停止執行。', 1;
END;

BEGIN TRY

    BEGIN TRANSACTION;

    WHILE @Date <= @EndDate
    BEGIN

        SET @StoreID = 1;

        WHILE @StoreID <= 2
        BEGIN

            -- 1. 各店家每日基本訂位筆數

            IF @StoreID = 1
            BEGIN
                -- 茶六
                IF DATEPART(WEEKDAY, @Date) IN (6, 7)
                    SET @DailyCount = 80 + FLOOR(RAND() * 41);
                ELSE
                    SET @DailyCount = 45 + FLOOR(RAND() * 31);

                SET @ArrivalRate = 0.95;
            END
            ELSE
            BEGIN
                -- 無老鍋
                IF DATEPART(WEEKDAY, @Date) IN (6, 7)
                    SET @DailyCount = 65 + FLOOR(RAND() * 36);
                ELSE
                    SET @DailyCount = 35 + FLOOR(RAND() * 26);

                SET @ArrivalRate = 0.93;
            END;


            -- 2. 年度營運調整係數
            -- 以2025年為基準

            SET @YearFactor =
                CASE YEAR(@Date)
                    WHEN 2021 THEN 0.85
                    WHEN 2022 THEN 0.90
                    WHEN 2023 THEN 0.95
                    WHEN 2024 THEN 0.98
                    WHEN 2025 THEN 1.00
                    WHEN 2026 THEN
                        CASE
                            WHEN @StoreID = 1 THEN 1.05
                            ELSE 1.08
                        END
                    ELSE 1.00
                END;


            -- 3. 月份與季節性調整

            SET @MonthFactor =
                CASE
                    -- 春節前後
                    WHEN MONTH(@Date) IN (1, 2) THEN 1.15

                    -- 母親節聚餐
                    WHEN MONTH(@Date) = 5 THEN 1.10

                    -- 暑假
                    WHEN MONTH(@Date) IN (7, 8) THEN 1.08

                    -- 年末聚餐
                    WHEN MONTH(@Date) = 12 THEN 1.15

                    ELSE 1.00
                END;


            -- 4. 2021年疫情及內用限制
            -- 以下為模擬係數，非實際店家營運紀錄

            IF @Date >= '2021-05-19'
               AND @Date < '2021-07-27'
            BEGIN
                SET @MonthFactor = 0.05;
                SET @ArrivalRate = 0.10;
            END
            ELSE IF @Date >= '2021-07-27'
                    AND @Date < '2021-09-01'
            BEGIN
                SET @MonthFactor = 0.45;
                SET @ArrivalRate = 0.85;
            END
            ELSE IF @Date >= '2021-09-01'
                    AND @Date < '2021-11-01'
            BEGIN
                SET @MonthFactor = 0.75;
                SET @ArrivalRate = 0.90;
            END;


            -- 5. 2022年疫情升溫

            IF YEAR(@Date) = 2022
               AND MONTH(@Date) IN (4, 5, 6)
            BEGIN
                SET @MonthFactor = @MonthFactor * 0.75;
                SET @ArrivalRate = @ArrivalRate - 0.05;
            END;


            -- 6. 星期五訂位增加15%

            IF DATEPART(WEEKDAY, @Date) = 5
                SET @DailyCount = @DailyCount * 1.15;


            -- 7. 無老鍋冬季訂位增加20%

            IF @StoreID = 2
               AND MONTH(@Date) IN (11, 12, 1, 2)
                SET @DailyCount = @DailyCount * 1.20;


            -- 8. 計算每日最終訂位筆數

            SET @DailyCount = CAST(
                @DailyCount * @YearFactor * @MonthFactor
                AS int
            );


            -- 9. 開始生成每日訂位資料

            SET @i = 1;

            WHILE @i <= @DailyCount
            BEGIN

                -- 預約人數分布

                SET @Random = RAND();

                SET @PartySize =
                    CASE
                        WHEN @Random < 0.40 THEN 2
                        WHEN @Random < 0.55 THEN 3
                        WHEN @Random < 0.80 THEN 4
                        WHEN @Random < 0.90 THEN 5
                        WHEN @Random < 0.97 THEN 6
                        ELSE 8
                    END;


                -- 判斷是否實際到店

                IF RAND() < @ArrivalRate
                BEGIN

                    -- 實際到店人數
                    SET @Random = RAND();

                    SET @ActualPartySize =
                        CASE
                            WHEN @Random < 0.85
                                THEN @PartySize

                            WHEN @Random < 0.95
                                THEN @PartySize - 1

                            ELSE @PartySize + 1
                        END;


                    -- 午餐40%、晚餐60%

                    IF RAND() < 0.40
                    BEGIN
                        -- 11:00～13:59
                        SET @Minute = 660 + FLOOR(RAND() * 180);
                    END
                    ELSE
                    BEGIN
                        -- 17:00～19:59
                        SET @Minute = 1020 + FLOOR(RAND() * 180);
                    END;


                    -- 計算實際入座時間

                    SET @SeatedAt = DATEADD(
                        MINUTE,
                        @Minute,
                        CAST(@Date AS datetime2)
                    );

                END
                ELSE
                BEGIN

                    -- 未到店
                    SET @ActualPartySize = NULL;
                    SET @SeatedAt = NULL;

                END;


                -- 10. 寫入資料庫

                INSERT INTO Reservations
                (
                    StoreID,
                    PartySize,
                    ActualPartySize,
                    SeatedAt
                )
                VALUES
                (
                    @StoreID,
                    @PartySize,
                    @ActualPartySize,
                    @SeatedAt
                );

                SET @i = @i + 1;

            END;

            SET @StoreID = @StoreID + 1;

        END;

        SET @Date = DATEADD(DAY, 1, @Date);

    END;

    COMMIT TRANSACTION;

    PRINT N'歷史訂位資料生成完成';

END TRY
BEGIN CATCH

    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;


-- 11. 確認各年度來客總數

SELECT
    StoreID,
    YEAR(SeatedAt) AS Years,
    SUM(ActualPartySize) AS Total
FROM Reservations
WHERE SeatedAt IS NOT NULL
GROUP BY StoreID, YEAR(SeatedAt)
ORDER BY StoreID, Years;