using System.Data;

namespace TasksManager.Tests.Integration;

public class DatabaseConnectionTests
{
    [Fact]
    public async Task CreateConnection_ShouldConnectToDataBase()
    {
        // Arrange
        using var connection = TestDataBase.CreateConnection();

        // Act
        await connection.OpenAsync();

        // Assert
        Assert.Equal(ConnectionState.Open, connection.State);
    }
}
