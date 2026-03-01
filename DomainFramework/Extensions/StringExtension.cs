using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data;

namespace MajaniFramework.Extensions;
public static class StringExtension
{

	public static DynamicParameters ToDynamicParameters(this int roomId)
	{
		var parameters = new DynamicParameters();
		parameters.Add("@RoomId", roomId, DbType.Int32);
		return parameters;
	}
}
