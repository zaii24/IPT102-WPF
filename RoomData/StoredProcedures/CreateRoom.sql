CREATE PROCEDURE [dbo].[CreateRoom]
    @RoomNumber INT,
    @RoomType NVARCHAR(50),
    @Capacity INT,
    @RoomId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    
    INSERT INTO [dbo].[RoomData] (RoomId, RoomNumber, RoomType, Capacity)
    VALUES (
        (SELECT ISNULL(MAX(RoomId), 0) + 1 FROM [dbo].[RoomData]),
        @RoomNumber,
        @RoomType,
        @Capacity
    );
    
    SET @RoomId = SCOPE_IDENTITY();
END;
