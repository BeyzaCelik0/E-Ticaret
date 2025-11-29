using ETicaret.Data;
using ETicaret.Services;
using Microsoft.Data.SqlClient;

namespace ETicaret.Data
{
    public class DatabaseManager
    {
        //private readonly string? _connectionString;

        //// Connection string'i appsettings.json'dan alıyoruz
        //public DatabaseManager(IConfiguration configuration)
        //{
        //    _connectionString = configuration.GetConnectionString("DefaultConnection");
        //}

        //// SQL Server bağlantısını döndüren metod
        //public SqlConnection GetConnection()
        //{
        //    return new SqlConnection(_connectionString);
        //}

        private readonly string _cs;
        public DatabaseManager(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("DefaultConnection")
                  ?? throw new Exception("Connection string NULL!");
        }
        public SqlConnection GetConnection() => new SqlConnection(_cs);


    }
}
