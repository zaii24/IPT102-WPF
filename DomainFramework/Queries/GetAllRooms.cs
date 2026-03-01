using System.Collections.Generic;
using System.Threading.Tasks;
using DomainMajani.Models;
using DomainMajani.Queries;
using MajaniRepository;

namespace FrameworkMajani.Queries
{
    public class GetAllRooms : IGetAllRooms
    {
        private readonly Repository _repository;

        public GetAllRooms(Repository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<RoomModel>> Execute()
        {
            var result = await _repository.GetDataAsync<RoomModel>("DefaultConnection", "[dbo].[GetAllRooms]", null);
            return result;
        }
    }
}