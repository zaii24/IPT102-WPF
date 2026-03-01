using DomainMajani.Models;
using DomainMajani.Queries;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using MajaniRepository;

namespace FrameworkMajani.Queries
{
	public class GetRoomByNumber : IGetRoomByNumber
	{
		private readonly Repository _repository;

		public GetRoomByNumber(Repository repository)
		{
			_repository = repository;
		}

		public async Task<RoomModel?> Execute(int roomNumber)
		{
			var parameters = new DynamicParameters();
			parameters.Add("@RoomNumber", roomNumber, DbType.Int32);

			var result = await _repository.GetDataAsync<RoomModel>("DefaultConnection", "[dbo].[GetRoomByNumber]", parameters);
			return result?.FirstOrDefault();
		}
	}
}