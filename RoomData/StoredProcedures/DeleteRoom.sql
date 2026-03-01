CREATE PROCEDURE [dbo].[DeleteRoom]
    @RoomId INT
AS
BEGIN
    SET NOCOUNT ON;
    
    DELETE FROM [dbo].[RoomData]
    WHERE RoomId = @RoomId;
END;

