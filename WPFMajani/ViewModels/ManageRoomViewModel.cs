using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using WPFMajani.Commands;
using WPFMajani.Services;
using DomainMajani.Commands;
using DomainMajani.Models;
using DomainMajani.Queries;

namespace WPFMajani.ViewModels
{
	public class ManageRoomViewModel : BaseViewModel
	{
		private RoomModel? _selectedRoom;
		private string? _inputRoomNumber;
		private string? _inputCapacity;
		private string? _inputRoomType;
		private string? _searchRoomNumber;
		private ObservableCollection<RoomModel> _rooms;
		private readonly IGetAllRooms? _getAllRooms;

		public ManageRoomViewModel(
			INavigationService navigationService,
			ICreateRoom createRoom,
			IUpdateRoom? updateRoom = null,
			IDeleteRoom? deleteRoom = null,
			IGetRoomByNumber? getRoomByNumber = null,
			IGetAllRooms? getAllRooms = null)
		{
			_rooms = new ObservableCollection<RoomModel>();
			_getAllRooms = getAllRooms;

			BackCommand = new OpenNavigateToRoomManagentCommand(navigationService);
			CreateRoomCommand = new NavigateToRoomManagementCommand(createRoom, this);
			UpdateRoomCommand = updateRoom != null ? new UpdateRoomCommand(updateRoom, this) : null;
			DeleteRoomCommand = deleteRoom != null ? new DeleteRoomCommand(deleteRoom, this) : null;
			GetRoomByNumberCommand = getRoomByNumber != null ? new GetRoomByNumberCommand(getRoomByNumber, this) : null;

			// Load rooms when view model is created
			LoadRoomsAsync();
		}

		private async void LoadRoomsAsync()
		{
			try
			{
				if (_getAllRooms != null)
				{
					var rooms = await _getAllRooms.Execute();
					if (rooms != null)
					{
						foreach (var room in rooms)
						{
							_rooms.Add(room);
						}
						System.Diagnostics.Debug.WriteLine($"Loaded {_rooms.Count} rooms from database");
					}
				}
			}
			catch (Exception ex)
			{
				System.Diagnostics.Debug.WriteLine($"Error loading rooms: {ex.Message}");
				System.Diagnostics.Debug.WriteLine($"Stack trace: {ex.StackTrace}");
			}
		}

		public ObservableCollection<RoomModel> Rooms
		{
			get => _rooms;
			set
			{
				_rooms = value;
				OnPropertyChanged(nameof(Rooms));
			}
		}

		public RoomModel? SelectedRoom
		{
			get => _selectedRoom;
			set
			{
				_selectedRoom = value;
				OnPropertyChanged(nameof(SelectedRoom));
				if (_selectedRoom != null)
				{
					InputRoomNumber = _selectedRoom.RoomNumber.ToString();
					InputCapacity = _selectedRoom.Capacity.ToString();
					InputRoomType = _selectedRoom.RoomType;
				}
			}
		}

		public string? InputRoomNumber
		{
			get => _inputRoomNumber;
			set
			{
				_inputRoomNumber = value;
				OnPropertyChanged(nameof(InputRoomNumber));
			}
		}

		public string? InputCapacity
		{
			get => _inputCapacity;
			set
			{
				_inputCapacity = value;
				OnPropertyChanged(nameof(InputCapacity));
			}
		}

		public string? InputRoomType
		{
			get => _inputRoomType;
			set
			{
				_inputRoomType = value;
				OnPropertyChanged(nameof(InputRoomType));
			}
		}

		public string? SearchRoomNumber
		{
			get => _searchRoomNumber;
			set
			{
				_searchRoomNumber = value;
				OnPropertyChanged(nameof(SearchRoomNumber));
			}
		}

		public int RoomId { get; set; }
		public int RoomNumber { get; set; }
		public string? RoomType { get; set; }
		public int Capacity { get; set; }
		public ICommand BackCommand { get; }
		public ICommand CreateRoomCommand { get; }
		public ICommand? UpdateRoomCommand { get; }
		public ICommand? DeleteRoomCommand { get; }
		public ICommand? GetRoomByNumberCommand { get; }
	}
}
