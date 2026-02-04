using Dapper;
using Microsoft.Data.SqlClient;
using OfficialDocsGenerator.Core.Models;

namespace OfficialDocsGenerator.Core.Data
{
    public class ContractRepository
    {
        public int Add(Contract contract)
        {
            using (SqlConnection connection =
                new SqlConnection(DbConfig.ConnectionString))
            {
                string sql =
                    "INSERT INTO Contracts " +
                    "(Customer, Executor, Amount, ContractDate, ValidUntil) " +
                    "VALUES (@Customer, @Executor, @Amount, @ContractDate, @ValidUntil); " +
                    "SELECT CAST(SCOPE_IDENTITY() as int);";

                return connection.QuerySingle<int>(sql, contract);
            }
        }

        public Contract GetById(int id)
        {
            using (SqlConnection connection =
                new SqlConnection(DbConfig.ConnectionString))
            {
                return connection.QuerySingle<Contract>(
                    "SELECT * FROM Contracts WHERE Id = @id",
                    new { id = id });
            }
        }
    }
}
