using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WPFMajani.ViewModels;
using DomainMajani.Queries;

namespace WPFMajani.Commands
{
	public class GetRoomByNumberCommand : CommandBase
	{
		private readonly IGetRoomByNumber _getRoomByNumber;
		private readonly ManageRoomViewModel _manageRoomViewModel;

		public GetRoomByNumberCommand(IGetRoomByNumber getRoomByNumber, ManageRoomViewModel manageRoomViewModel)
		{
			_getRoomByNumber = getRoomByNumber;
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
				if (string.IsNullOrEmpty(_manageRoomViewModel.SearchRoomNumber))
				{
					System.Diagnostics.Debug.WriteLine("Please enter a room number to search.");
					return;
				}

				var roomNumber = int.Parse(_manageRoomViewModel.SearchRoomNumber);
				var room = await _getRoomByNumber.Execute(roomNumber);

				if (room != null)
				{
					_manageRoomViewModel.Rooms.Clear();
					_manageRoomViewModel.Rooms.Add(room);
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error searching for room: {ex.Message}");
			}
		}
	}
}
