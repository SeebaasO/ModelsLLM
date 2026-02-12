using ChatGPT.Models.Response;
using ChatGPT.Repository.IRepository;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using System.Data;

namespace ChatGPT.Repository
{
    public class SqlFactoryRepository : ISqlFactoryRepository
    {
        private readonly ConnectionStrings _connectionStrings;

        public SqlFactoryRepository(IOptionsSnapshot<ConnectionStrings> connectionStrings)
        {
            _connectionStrings = connectionStrings.Value;
        }

        public bool BulkInsert(DataTable dataTable, string table)
        {
            bool result = false;
            SqlConnection dbConn = new SqlConnection(_connectionStrings.DefaultConnection);
            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_connectionStrings.DefaultConnection))
                {
                    using (SqlBulkCopy sqlBulkCopy = new SqlBulkCopy(sqlConnection.ConnectionString, SqlBulkCopyOptions.TableLock))
                    {
                        sqlBulkCopy.BatchSize = dataTable.Rows.Count;
                        sqlBulkCopy.DestinationTableName = table;
                        sqlConnection.Open();
                        sqlBulkCopy.WriteToServer(dataTable);
                        sqlConnection.Close();
                        sqlBulkCopy.Close();
                        result = true;
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }

            return result;
        }

        public bool ExecuteQuery(string Query)
        {
            bool result = false;

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_connectionStrings.DefaultConnection))
                {
                    SqlCommand sqlCommand = new SqlCommand(Query, sqlConnection);
                    sqlConnection.Open();
                    sqlCommand.ExecuteNonQuery();
                    result = true;
                }
            }
            catch (Exception)
            {
                throw;
            }

            return result;
        }

        public DataTable ExecuteSelect(string query)
        {
            DataTable dataTable = new DataTable();

            try
            {
                using (SqlConnection sqlConnection = new SqlConnection(_connectionStrings.DefaultConnection))
                {
                    using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                    using (SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(sqlCommand))
                    {
                        sqlDataAdapter.Fill(dataTable);
                    }
                }

            }
            catch (Exception)
            {
                throw;
            }

            return dataTable;
        }
    }
}
