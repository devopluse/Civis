// Civis.Infrastructure.Database
using System.Data;
using MySql.Data.MySqlClient;
using Civis.Infrastructure.Interfaces;

public sealed class MySqlConnectionFactory : IMySqlConnectionFactory
{
    private readonly string _cs;

    public MySqlConnectionFactory(string connectionString)
        => _cs = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

    public IDbConnection Create() => new MySqlConnection(_cs);
}