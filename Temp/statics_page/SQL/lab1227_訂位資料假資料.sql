CREATE TABLE Stores
(
    StoreID int IDENTITY(1,1) PRIMARY KEY,
    StoreName nvarchar(50) NOT NULL
);

INSERT INTO Stores (StoreName)
VALUES (N'茶六'), (N'無老鍋');
CREATE TABLE Reservations
(
    ReservationID int IDENTITY(1,1) PRIMARY KEY,

    StoreID int NOT NULL,

    PartySize int NOT NULL
        CHECK (PartySize > 0),

    ActualPartySize int NULL
        CHECK (ActualPartySize >= 0),

    SeatedAt datetime2 NULL,

    FOREIGN KEY (StoreID)
        REFERENCES Stores(StoreID)
);


SET NOCOUNT ON;
SET DATEFIRST 1;

DECLARE @Date date = '2025-01-01';
DECLARE @EndDate date = '2026-12-31';

DECLARE @StoreID int;
DECLARE @DailyCount int;
DECLARE @Counter int;
DECLARE @Weekday int;
DECLARE @ArrivalRate int;

DECLARE @PartySize int;
DECLARE @ActualPartySize int;
DECLARE @SeatedAt datetime2;

DECLARE @Random int;
DECLARE @Minute int;

WHILE @Date <= @EndDate
BEGIN
    SET @Weekday = DATEPART(WEEKDAY, @Date);
    SET @StoreID = 1;

    WHILE @StoreID <= 2
    BEGIN
        -- 茶六
        IF @StoreID = 1
        BEGIN
            SET @ArrivalRate = 95;

            IF @Weekday IN (6, 7)
                SET @DailyCount = 80 + FLOOR(RAND() * 41);
            ELSE
                SET @DailyCount = 45 + FLOOR(RAND() * 31);

            -- 2026 年成長
            IF YEAR(@Date) = 2026
                SET @DailyCount = ROUND(@DailyCount * 1.05, 0);
        END

        -- 無老鍋
        ELSE
        BEGIN
            SET @ArrivalRate = 93;

            IF @Weekday IN (6, 7)
                SET @DailyCount = 65 + FLOOR(RAND() * 36);
            ELSE
                SET @DailyCount = 35 + FLOOR(RAND() * 26);

            -- 冬季用餐需求增加
            IF MONTH(@Date) IN (11, 12, 1, 2)
                SET @DailyCount = ROUND(@DailyCount * 1.20, 0);

            -- 2026 年成長
            IF YEAR(@Date) = 2026
                SET @DailyCount = ROUND(@DailyCount * 1.08, 0);
        END

        -- 星期五訂位量增加
        IF @Weekday = 5
            SET @DailyCount = ROUND(@DailyCount * 1.15, 0);

        SET @Counter = 1;

        WHILE @Counter <= @DailyCount
        BEGIN
            SET @Random = FLOOR(RAND() * 100);

            -- 茶六預訂人數
            IF @StoreID = 1
            BEGIN
                SET @PartySize =
                    CASE
                        WHEN @Random < 45 THEN 2
                        WHEN @Random < 55 THEN 3
                        WHEN @Random < 85 THEN 4
                        WHEN @Random < 90 THEN 5
                        WHEN @Random < 97 THEN 6
                        ELSE 7 + FLOOR(RAND() * 4)
                    END;
            END

            -- 無老鍋預訂人數
            ELSE
            BEGIN
                SET @PartySize =
                    CASE
                        WHEN @Random < 30 THEN 2
                        WHEN @Random < 40 THEN 3
                        WHEN @Random < 70 THEN 4
                        WHEN @Random < 80 THEN 5
                        WHEN @Random < 95 THEN 6
                        ELSE 7 + FLOOR(RAND() * 4)
                    END;
            END

            -- 判斷是否到店
            IF FLOOR(RAND() * 100) < @ArrivalRate
            BEGIN
                SET @Random = FLOOR(RAND() * 100);

                -- 實際到店人數
                SET @ActualPartySize =
                    CASE
                        WHEN @Random < 85 THEN @PartySize
                        WHEN @Random < 95 THEN @PartySize - 1
                        ELSE @PartySize + 1
                    END;

                SET @Random = FLOOR(RAND() * 100);

                -- 茶六熱門時段
                IF @StoreID = 1
                BEGIN
                    SET @Minute =
                        CASE
                            WHEN @Random < 10
                                THEN 660 + FLOOR(RAND() * 60)
                            WHEN @Random < 35
                                THEN 720 + FLOOR(RAND() * 90)
                            WHEN @Random < 45
                                THEN 810 + FLOOR(RAND() * 210)
                            WHEN @Random < 55
                                THEN 1020 + FLOOR(RAND() * 60)
                            WHEN @Random < 90
                                THEN 1080 + FLOOR(RAND() * 120)
                            ELSE 1200 + FLOOR(RAND() * 180)
                        END;
                END

                -- 無老鍋熱門時段
                ELSE
                BEGIN
                    SET @Minute =
                        CASE
                            WHEN @Random < 8
                                THEN 660 + FLOOR(RAND() * 60)
                            WHEN @Random < 28
                                THEN 720 + FLOOR(RAND() * 90)
                            WHEN @Random < 38
                                THEN 810 + FLOOR(RAND() * 210)
                            WHEN @Random < 48
                                THEN 1020 + FLOOR(RAND() * 60)
                            WHEN @Random < 83
                                THEN 1080 + FLOOR(RAND() * 150)
                            WHEN @Random < 95
                                THEN 1230 + FLOOR(RAND() * 150)
                            ELSE 1380 + FLOOR(RAND() * 60)
                        END;
                END

                -- 產生實際入座日期與時間
                SET @SeatedAt = DATEADD(
                    MINUTE,
                    @Minute,
                    CAST(@Date AS datetime2)
                );
            END

            -- 未到店
            ELSE
            BEGIN
                SET @ActualPartySize = NULL;
                SET @SeatedAt = NULL;
            END

            -- 寫入資料庫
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

            SET @Counter += 1;
        END

        SET @StoreID += 1;
    END

    SET @Date = DATEADD(DAY, 1, @Date);
END