using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace ClinicaDentalApp.Data
{
    public static class ConexionDB
    {
        private static readonly string _connectionString;

        static ConexionDB()
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            _connectionString = config.GetConnectionString("ClinicaDentalDB")
                ?? throw new InvalidOperationException("No se encontró la cadena de conexión ClinicaDentalDB.");
        }

        public static SqlConnection ObtenerConexion()
        {
            return new SqlConnection(_connectionString);
        }
    }
}