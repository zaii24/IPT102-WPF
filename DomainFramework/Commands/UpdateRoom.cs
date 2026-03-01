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

public class UpdateRoom : IUpdateRoom
{
	private readonly Repository _repository;
	public UpdateRoom(Repository repository)
	{
		_repository = repository;
	}

	public async Task Execute(RoomModel room)
	{
		var parameters = room.ToDynamicParameters();
		await _repository.SaveDataAsync("DefaultConnection", "[dbo].[UpdateRoom]", parameters);
	}
}									

