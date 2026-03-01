using System.Collections.Generic;
using System.Threading.Tasks;
using DomainMajani.Models;

namespace DomainMajani.Queries
{
    public interface IGetAllRooms
    {
        Task<IEnumerable<RoomModel>> Execute();
    }
}