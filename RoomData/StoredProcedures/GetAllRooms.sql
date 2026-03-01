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
END