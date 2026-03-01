using DomainMajani.Commands;
using DomainMajani.Models;
using MajaniFramework.Extensions;
using MajaniRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MajaniFramework.Commands;

public class CreateRoom : ICreateRoom
{
	private readonly Repository _repository;

	public CreateRoom(Repository repository)
	{
		_repository = repository;
	}

	public async Task Execute(RoomModel room)
	{
		var parameters = room.ToDynamicParameters();
		await _repository.SaveDataAsync("DefaultConnection", "[dbo].[CreateRoom]", parameters);
		
		// Capture the generated RoomId from the OUTPUT parameter
		room.RoomId = parameters.Get<int>("@RoomId");
	}
}
