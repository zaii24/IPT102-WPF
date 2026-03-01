-- ============================================
-- DATABASE: Room Management System
-- ============================================

-- Drop existing objects (optional - for clean setup)
IF OBJECT_ID('dbo.GetRoomByNumber', 'P') IS NOT NULL DROP PROCEDURE dbo.GetRoomByNumber;
IF OBJECT_ID('dbo.GetAllRooms', 'P') IS NOT NULL DROP PROCEDURE dbo.GetAllRooms;
IF OBJECT_ID('dbo.UpdateRoom', 'P') IS NOT NULL DROP PROCEDURE dbo.UpdateRoom;
IF OBJECT_ID('dbo.DeleteRoom', 'P') IS NOT NULL DROP PROCEDURE dbo.DeleteRoom;
IF OBJECT_ID('dbo.CreateRoom', 'P') IS NOT NULL DROP PROCEDURE dbo.CreateRoom;
IF OBJECT_ID('dbo.RoomData', 'U') IS NOT NULL DROP TABLE dbo.RoomData;
GO

-- ============================================
-- 1. CREATE TABLE
-- ============================================
CREATE TABLE [dbo].[RoomData]
(
    [RoomID] NVARCHAR(50) NOT NULL,
    [RoomNumber] NVARCHAR(10) NOT NULL,
    [Capacity] INT NOT NULL DEFAULT 1,
    [RoomType] NVARCHAR(50) NOT NULL DEFAULT 'Standard',
   
    
    
    CONSTRAINT [PK_RoomData] PRIMARY KEY CLUSTERED ([RoomID] ASC),
    CONSTRAINT [UQ_RoomNumberData] UNIQUE ([RoomNumber]),
    CONSTRAINT [CHK_RoomCapacity] CHECK ([Capacity] > 0)
);
GO

CREATE NONCLUSTERED INDEX [IX_Room_Type] ON [dbo].[RoomData]([RoomType]);
GO

-- ============================================
-- 2. STORED PROCEDURES - CRUD OPERATIONS
-- ============================================

-- INSERT: Create new room
CREATE PROCEDURE [dbo].[CreateRoom]
    @RoomNumber INT,
    @RoomType NVARCHAR(MAX),
    @Capacity INT,
    @RoomId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO [dbo].[RoomData] (RoomNumber, RoomType, Capacity)
    VALUES (@RoomNumber, @RoomType, @Capacity);
    
    SET @RoomId = SCOPE_IDENTITY();
END;
GO
-- UPDATE: Modify existing room
CREATE PROCEDURE [dbo].[UpdateRoom]
    @RoomId NVARCHAR(50),
    @RoomNumber INT,
    @RoomType NVARCHAR(MAX),
    @Capacity INT
AS
BEGIN
    SET NOCOUNT ON;
    
    UPDATE [dbo].[RoomData]
    SET RoomNumber = @RoomNumber,
        RoomType = @RoomType,
        Capacity = @Capacity
    WHERE RoomId = @RoomId;
END;
GO

CREATE PROCEDURE [dbo].[DeleteRoom]
    @RoomId NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM [dbo].[RoomData]
    WHERE RoomId = @RoomId;
END;

GO
CREATE PROCEDURE [dbo].[GetRoomByNumber]
    @RoomNumber INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT RoomId, RoomNumber, RoomType, Capacity
    FROM [dbo].[RoomData]
    WHERE RoomNumber = @RoomNumber;
END;

GO
CREATE PROCEDURE [dbo].[GetAllRooms]
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        RoomId,
        RoomNumber,
        Capacity,
        RoomType
    FROM [dbo].[RoomData]
    ORDER BY RoomNumber;
END;