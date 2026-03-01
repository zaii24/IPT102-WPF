using Dapper;
using DomainMajani.Commands;
using DomainMajani.Models;
using MajaniFramework.Extensions;
using MajaniRepository;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MajaniFramework.Commands;

public class DeleteRoom : IDeleteRoom
{
	private readonly Repository _repository;
	public DeleteRoom(Repository repository)
	{
		_repository = repository;
	}

	public async Task Execute(RoomModel model)
	{
		var parameters = new DynamicParameters();
		parameters.Add("@RoomId", model.RoomId, DbType.Int32);
		await _repository.SaveDataAsync("DefaultConnection", "[dbo].[DeleteRoom]", parameters);
	}
}
