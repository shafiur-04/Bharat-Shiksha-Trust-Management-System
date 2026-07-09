using System.Configuration;
using MySql.Data.MySqlClient;

namespace BharatShikshaTrustManagementSystem.Data
{
    public static class DbConnectionFactory
    {
        private const int CommandTimeoutSeconds = 10;

        public static MySqlConnection CreateConnection()
        {
            var connectionString = ConfigurationManager.ConnectionStrings["MySqlConnection"].ConnectionString;
            return new MySqlConnection(connectionString);
        }

        public static MySqlCommand CreateCommand(string sql, MySqlConnection connection)
        {
            return new MySqlCommand(sql, connection)
            {
                CommandTimeout = CommandTimeoutSeconds
            };
        }

        public static MySqlCommand CreateCommand(string sql, MySqlConnection connection, MySqlTransaction transaction)
        {
            return new MySqlCommand(sql, connection, transaction)
            {
                CommandTimeout = CommandTimeoutSeconds
            };
        }
    }
}
