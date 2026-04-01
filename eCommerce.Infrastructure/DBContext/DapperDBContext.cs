using Microsoft.Extensions.Configuration;
using Npgsql;
using System;
using System.Data;
using System.Data.Common;
using System.Linq;

namespace eCommerce.Infrastructure.DBContext;

public class DapperDBContext
{
    public readonly IConfiguration _configuration;
    private readonly IDbConnection _connection;

    public DapperDBContext(IConfiguration configuration)
    {
        _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));

        string connectionString = _configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found in configuration.");

        // Try direct creation first (works when connection string is already PostgreSQL-style).
        try
        {
            _connection = new NpgsqlConnection(connectionString);
            return;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("The provided connection string has an invalid format.", ex);
        }
    }

        // Helper to check keys case-insensitively.
        
    public IDbConnection DbConnection => _connection;
}
