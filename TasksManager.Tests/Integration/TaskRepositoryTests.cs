using Domain.Enums;
using Domain.Models;
using Infrastructure.Repositories;

namespace TasksManager.Tests.Integration;

public class TaskRepositoryTests
{
    [Fact]
    public async Task CreateTaskAsync_ShouldPersistTask()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var task = new TaskModel
        {
            Id = Guid.NewGuid(),
            Name = "integration test task",
            Description = "Testing task creation.",
            Priority = PriorityEnum.Medium,
            LimitDate = DateTime.UtcNow.AddDays(7),
            Status = StatusEnum.Waiting
        };

        try
        {
            await repository.CreateTaskAsync(task);

            var result = await repository.GetTaskByIdAsync(task.Id);

            Assert.NotNull(result);
            Assert.Equal(task.Id, result.Id);
            Assert.Equal(task.Name, result.Name);
            Assert.Equal(task.Description, result.Description);
            Assert.Equal(task.Priority, result.Priority);
            Assert.Equal(task.Status, result.Status);
        }
        finally
        {
            await repository.DeleteTaskAsync(task.Id);
        }
    }
}
