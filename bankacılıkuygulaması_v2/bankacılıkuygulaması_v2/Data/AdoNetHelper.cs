using System.Data;
using System.Data.SqlClient;

namespace bankacılıkuygulaması_v2.Data
{
    /// <summary>
    /// ADO.NET ile veritabanı işlemleri için helper sınıf
    /// Stored Procedure'ler için kullanılacak
    /// </summary>
    public class AdoNetHelper : IDisposable
    {
        private readonly string _connectionString;
        private SqlConnection? _connection;

        public AdoNetHelper()
        {
            _connectionString = System.Configuration.ConfigurationManager
                .ConnectionStrings["BankingDbConnection"]?.ConnectionString 
                ?? "Server=localhost;Database=BankingDB;Integrated Security=true;TrustServerCertificate=true;";
        }

        public SqlConnection GetConnection()
        {
            if (_connection == null || _connection.State != ConnectionState.Open)
            {
                _connection = new SqlConnection(_connectionString);
                _connection.Open();
            }
            return _connection;
        }

        public async Task<SqlDataReader> ExecuteReaderAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            var command = new SqlCommand(storedProcedureName, GetConnection())
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            // CommandBehavior.CloseConnection ile reader kapatıldığında connection da kapanır
            return await command.ExecuteReaderAsync(CommandBehavior.CloseConnection);
        }

        public async Task<int> ExecuteNonQueryAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            using var command = new SqlCommand(storedProcedureName, GetConnection())
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return await command.ExecuteNonQueryAsync();
        }

        public async Task<object?> ExecuteScalarAsync(string storedProcedureName, params SqlParameter[] parameters)
        {
            using var command = new SqlCommand(storedProcedureName, GetConnection())
            {
                CommandType = CommandType.StoredProcedure
            };

            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }

            return await command.ExecuteScalarAsync();
        }

        public void Dispose()
        {
            if (_connection != null && _connection.State == ConnectionState.Open)
            {
                _connection.Close();
                _connection.Dispose();
            }
        }
    }
}

