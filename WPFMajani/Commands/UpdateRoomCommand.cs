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
	public class UpdateRoomCommand : CommandBase
	{
		private readonly IUpdateRoom _updateRoom;
		private readonly ManageRoomViewModel _manageRoomViewModel;

		public UpdateRoomCommand(IUpdateRoom updateRoom, ManageRoomViewModel manageRoomViewModel)
		{
			_updateRoom = updateRoom;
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
				if (_manageRoomViewModel.SelectedRoom == null)
				{
					System.Diagnostics.Debug.WriteLine("No room selected for update.");
					return;
				}

				// Validate input fields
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

				var room = new RoomModel(
					_manageRoomViewModel.SelectedRoom.RoomId,
					roomNumber,
					_manageRoomViewModel.InputRoomType,
					capacity
				);

				System.Diagnostics.Debug.WriteLine($"Updating room: RoomId={room.RoomId}, RoomNumber={roomNumber}, RoomType={_manageRoomViewModel.InputRoomType}, Capacity={capacity}");

				await _updateRoom.Execute(room);

				// Update the selected room in the collection
				var index = _manageRoomViewModel.Rooms.IndexOf(_manageRoomViewModel.SelectedRoom);
				if (index >= 0)
				{
					_manageRoomViewModel.Rooms[index] = room;
				}

				System.Diagnostics.Debug.WriteLine("Room updated successfully");

				_manageRoomViewModel.SelectedRoom = null;
				_manageRoomViewModel.InputRoomNumber = string.Empty;
				_manageRoomViewModel.InputCapacity = string.Empty;
				_manageRoomViewModel.InputRoomType = string.Empty;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error updating room: {ex.Message}");
				System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
			}
		}
	}
}
