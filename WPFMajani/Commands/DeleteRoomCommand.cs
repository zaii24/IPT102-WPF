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
	public class DeleteRoomCommand : CommandBase
	{
		private readonly IDeleteRoom _deleteRoom;
		private readonly ManageRoomViewModel _manageRoomViewModel;

		public DeleteRoomCommand(IDeleteRoom deleteRoom, ManageRoomViewModel manageRoomViewModel)
		{
			_deleteRoom = deleteRoom;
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
					System.Diagnostics.Debug.WriteLine("No room selected for deletion.");
					return;
				}

				System.Diagnostics.Debug.WriteLine($"Deleting room: RoomId={_manageRoomViewModel.SelectedRoom.RoomId}");

				await _deleteRoom.Execute(_manageRoomViewModel.SelectedRoom);

				// Remove the room from the collection
				_manageRoomViewModel.Rooms.Remove(_manageRoomViewModel.SelectedRoom);

				System.Diagnostics.Debug.WriteLine("Room deleted successfully");

				_manageRoomViewModel.SelectedRoom = null;
				_manageRoomViewModel.InputRoomNumber = string.Empty;
				_manageRoomViewModel.InputCapacity = string.Empty;
				_manageRoomViewModel.InputRoomType = string.Empty;
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error deleting room: {ex.Message}");
				System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
			}
		}
	}
}
