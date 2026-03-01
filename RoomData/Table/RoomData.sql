CREATE TABLE [dbo].[RoomData]
(
	[RoomId] NVARCHAR(50) NOT NULL PRIMARY KEY,
	[RoomNumber] INT NOT NULL,
	[RoomType] NVARCHAR(50) NOT NULL,
	[Capacity] INT NOT NULL,
)
