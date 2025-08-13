
using System;
using Microsoft.Extensions.Configuration;
using MySqlConnector;

namespace ApiIncidentes.Infrastructure
{
    public interface IMySqlConnectionFactory
    {
        MySqlConnector.MySqlConnection Create();
    }

    public class MySqlConnectionFactory : IMySqlConnectionFactory
    {
        private readonly string _cs;
        public MySqlConnectionFactory(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("MySql")
                ?? throw new InvalidOperationException("Falta ConnectionStrings:MySql");
        }

        public MySqlConnection Create() => new MySqlConnection(_cs);
    }
}
