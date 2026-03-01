using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFMajani.ViewModels;
using DomainMajani.Commands;
using DomainMajani.Models;

namespace WPFMajani.Commands
{
	public class NavigateToRoomManagementCommand : CommandBase
	{
		private readonly ICreateRoom _createRoom;
		private readonly ManageRoomViewModel _manageRoomViewModel;

		public NavigateToRoomManagementCommand(ICreateRoom createRoom, ManageRoomViewModel manageRoomViewModel)
		{
			_createRoom = createRoom;
			_manageRoomViewModel = manageRoomViewModel;
		}

		public override void Execute(object? parameter)
		{
			ExecuteAsync();
		}

		private async void ExecuteAsync()
		{
			try
			{
				// Validate input fields
				if (string.IsNullOrWhiteSpace(_manageRoomViewModel.InputRoomNumber) ||
					string.IsNullOrWhiteSpace(_manageRoomViewModel.InputCapacity) ||
					string.IsNullOrWhiteSpace(_manageRoomViewModel.InputRoomType))
				{
					System.Diagnostics.Debug.WriteLine("Error: Please fill in all fields (Room Number, Capacity, Room Type)");
					return;
				}

				// Parse input values
				if (!int.TryParse(_manageRoomViewModel.InputRoomNumber, out int roomNumber))
				{
					System.Diagnostics.Debug.WriteLine("Error: Room Number must be a valid number");
					return;
				}

				if (!int.TryParse(_manageRoomViewModel.InputCapacity, out int capacity))
				{
					System.Diagnostics.Debug.WriteLine("Error: Capacity must be a valid number");
					return;
				}

				string roomType = _manageRoomViewModel.InputRoomType;

				System.Diagnostics.Debug.WriteLine($"Creating room: RoomNumber={roomNumber}, Capacity={capacity}, RoomType={roomType}");

				// Create room model for display (with temporary ID)
				var displayRoom = new RoomModel(
					_manageRoomViewModel.Rooms.Count + 1,
					roomNumber,
					roomType,
					capacity
				);

				// Add to collection FIRST so user sees it immediately
				_manageRoomViewModel.Rooms.Add(displayRoom);
				System.Diagnostics.Debug.WriteLine($"Room added to collection. Total rooms: {_manageRoomViewModel.Rooms.Count}");

				// Clear input fields
				_manageRoomViewModel.InputRoomNumber = string.Empty;
				_manageRoomViewModel.InputCapacity = string.Empty;
				_manageRoomViewModel.InputRoomType = string.Empty;

				// Try to save to database (fire and forget)
				try
				{
					var dbRoom = new RoomModel(0, roomNumber, roomType, capacity);
					await _createRoom.Execute(dbRoom);
					System.Diagnostics.Debug.WriteLine("Room saved to database successfully");
				}
				catch (Exception dbEx)
				{
					System.Diagnostics.Debug.WriteLine($"Error: Database save failed: {dbEx.Message}");
					System.Diagnostics.Debug.WriteLine($"Stack trace: {dbEx.StackTrace}");
					
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error creating room: {ex.Message}");
				System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
			}
		}
	}
}
