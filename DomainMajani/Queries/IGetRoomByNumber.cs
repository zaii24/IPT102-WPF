using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainMajani.Models;

namespace DomainMajani.Queries
{
	public interface IGetRoomByNumber
	{
		Task<RoomModel?> Execute(int roomNumber);
	}
}
