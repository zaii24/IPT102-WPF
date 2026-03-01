using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using DomainMajani;
using Microsoft.Extensions.Configuration;
using Microsoft.Data.SqlClient;
using System.Data;

namespace MajaniRepository
{
	public class Repository
	{
		private readonly IConfiguration _configuration;

		public Repository(IConfiguration configuration)
		{
			_configuration = configuration;
		}

		public async Task SaveDataAsync(string connectionName, string storedProcedureName, DynamicParameters parameters)
		{
			var connectionString = _configuration.GetConnectionString("DefaultConnection");

			using IDbConnection connection = new SqlConnection(connectionString);
			await connection.ExecuteAsync(storedProcedureName, parameters, commandType: CommandType.StoredProcedure);
		}

		public async Task<IEnumerable<T>?> GetDataAsync<T>(string connectionName, string storedProcedureName, DynamicParameters? parameters) where T : class
		{
			var connectionString = _configuration.GetConnectionString("DefaultConnection");

			using IDbConnection connection = new SqlConnection(connectionString);
			if (parameters != null) return await connection.QueryAsync<T>(storedProcedureName, parameters, commandType: CommandType.StoredProcedure);
			else return await connection.QueryAsync<T>(storedProcedureName, new { }, commandType: CommandType.StoredProcedure);
		}
	}
}
