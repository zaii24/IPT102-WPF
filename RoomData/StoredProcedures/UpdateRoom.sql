CREATE PROCEDURE [dbo].[UpdateRoom]
    @RoomId INT,
    @RoomNumber INT,
    @RoomType NVARCHAR(50),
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