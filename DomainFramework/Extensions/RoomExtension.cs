using Dapper;
using DomainMajani.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MajaniFramework.Extensions;
public static class RoomExtension
{

	public static DynamicParameters ToDynamicParameters(this RoomModel room)
	{
		var parameters = new DynamicParameters();
		parameters.Add("@RoomId", room.RoomId, DbType.Int32);
		parameters.Add("@RoomNumber", room.RoomNumber, DbType.Int32);
		parameters.Add("@RoomType", room.RoomType, DbType.String);
		parameters.Add("@Capacity", room.Capacity, DbType.Int32);
		return parameters;
	}
}
