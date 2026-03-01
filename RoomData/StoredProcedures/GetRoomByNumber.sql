CREATE PROCEDURE [dbo].[GetRoomByNumber]
    @RoomNumber INT
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT RoomId, RoomNumber, RoomType, Capacity
    FROM [dbo].[RoomData]
    WHERE RoomNumber = @RoomNumber;
END;
