using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using WPFMajani.ViewModels;
using DomainMajani.Queries;
using DomainMajani.Models;

namespace WPFMajani.Commands
{
    public class LoadRoomsCommand : CommandBase
    {
        private readonly IGetAllRooms _getAllRooms;
        private readonly ManageRoomViewModel _manageRoomViewModel;

        public LoadRoomsCommand(IGetAllRooms getAllRooms, ManageRoomViewModel manageRoomViewModel)
        {
            _getAllRooms = getAllRooms;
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
                var rooms = await _getAllRooms.Execute();
                _manageRoomViewModel.Rooms.Clear();
                
                if (rooms != null)
                {
                    foreach (var room in rooms)
                    {
                        _manageRoomViewModel.Rooms.Add(room);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading rooms: {ex.Message}");
            }
        }
    }
}