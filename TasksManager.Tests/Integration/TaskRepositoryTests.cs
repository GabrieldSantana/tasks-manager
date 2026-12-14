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

    [Fact]
    public async Task UpdateTaskASync_ShouldUpdateTask()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var task = new TaskModel
        {
            Id = Guid.NewGuid(),
            Name = "Original task",
            Description = "Original description.",
            Priority = PriorityEnum.Low,
            LimitDate = DateTime.UtcNow.AddDays(7),
            Status = StatusEnum.Waiting
        };

        try
        {
            await repository.CreateTaskAsync(task);

            // Update the task
            task.Name = "Updated Task";
            task.Description = "Updated Description";
            task.Priority = PriorityEnum.High;
            task.LimitDate = DateTime.UtcNow.AddDays(14);
            task.Status = StatusEnum.InProgress;

            await repository.UpdateTaskAsync(task);
            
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

    [Fact]
    public async Task DeleteTaskAsync_ShouldDeleteTask()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var task = new TaskModel
        {
            Id = Guid.NewGuid(),
            Name = "Task to delete",
            Description = "Tsting task deletion.",
            Priority = PriorityEnum.Medium,
            LimitDate = DateTime.UtcNow.AddDays(7),
            Status = StatusEnum.Waiting
        };

        await repository.CreateTaskAsync(task);

        await repository.DeleteTaskAsync(task.Id);

        var result = await repository.GetTaskByIdAsync(task.Id);

        Assert.Null(result);
    }

}
