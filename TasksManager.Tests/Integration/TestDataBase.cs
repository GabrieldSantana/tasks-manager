using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace TasksManager.Tests.Integration;

public static class TestDataBase
{
    private static readonly IConfiguration Configuration = 
        new ConfigurationBuilder().AddUserSecrets(typeof(TestDataBase).Assembly).Build();
        

    public static SqlConnection CreateConnection()
    {
        var connectionString = Configuration.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connectionString))
            throw new InvalidOperationException("Database connection string not configured.");

        return new SqlConnection(connectionString);
    }
}
