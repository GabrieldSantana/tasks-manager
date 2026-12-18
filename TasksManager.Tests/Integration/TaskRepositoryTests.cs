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
    public async Task UpdateTaskAsync_ShouldUpdateTask()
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
            Description = "Testing task deletion.",
            Priority = PriorityEnum.Medium,
            LimitDate = DateTime.UtcNow.AddDays(7),
            Status = StatusEnum.Waiting
        };

        await repository.CreateTaskAsync(task);

        await repository.DeleteTaskAsync(task.Id);

        var result = await repository.GetTaskByIdAsync(task.Id);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetTasksAsync_ShouldReturnPaginatedTasks()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"Task 1 {identifier}",
                Description = "First task.",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"Task 2 {identifier}",
                Description = "Second task.",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(14),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"Task 3 {identifier}",
                Description = "Third task.",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(21),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 2,
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            Assert.Equal(2, result.Items.Count);
            Assert.Equal(3, result.TotalItems);
            Assert.Equal(1, result.PageNumber);
            Assert.Equal(2, result.PageSize);
            Assert.Equal(2, result.TotalPages);
        }
        finally
        {
            foreach (var task in tasks)
            {
                await repository.DeleteTaskAsync(task.Id);
            }
        }
    }


    [Fact]
    public async Task GetTasksAsync_ShouldFilterTasksByPriority()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier} - Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                Priority = PriorityEnum.High,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Name",
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            Assert.Single(result.Items);
            Assert.Equal(1, result.TotalItems);
            Assert.All(
                result.Items,
                task => Assert.Equal(PriorityEnum.High, task.Priority)
            );
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldFilterTasksByStatus()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                Status = StatusEnum.InProgress,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Name",
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            Assert.Single(result.Items);
            Assert.Equal(1, result.TotalItems);
            Assert.All(
                result.Items,
                task => Assert.Equal(StatusEnum.InProgress, task.Status)
            );
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldFilterTasksByLimitDate()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");
        var limitDate = new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc);

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = limitDate,
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = limitDate.AddDays(1),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = limitDate.AddDays(2),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                LimitDate = limitDate,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Name",
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            Assert.Single(result.Items);
            Assert.Equal(1, result.TotalItems);
            Assert.Equal(tasks[0].Id, result.Items[0].Id);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByNameAscending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Charlie",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Alpha",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Bravo",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Name",
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedNames = tasks
                .Select(task => task.Name)
                .OrderBy(name => name)
                .ToList();

            var actualNames = result.Items
                .Select(task => task.Name)
                .ToList();

            Assert.Equal(expectedNames, actualNames);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByNameDescending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Charlie",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Alpha",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Bravo",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Name",
                Descending = true
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedNames = tasks
                .Select(task => task.Name)
                .OrderByDescending(name => name)
                .ToList();

            var actualNames = result.Items
                .Select(task => task.Name)
                .ToList();

            Assert.Equal(expectedNames, actualNames);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByPriorityAscending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Priority",
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedPriorities = new[]
            {
                PriorityEnum.High, PriorityEnum.Medium, PriorityEnum.Low
            };

            var actualPriorities = result.Items
                .Select(task => task.Priority)
                .ToArray();

            Assert.Equal(expectedPriorities, actualPriorities);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByPriorityDescending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Priority",
                Descending = true
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedPriorities = new[]
            {
                PriorityEnum.Low, PriorityEnum.Medium, PriorityEnum.High
            };

            var actualPriorities = result.Items
                .Select(task => task.Priority)
                .ToArray();

            Assert.Equal(expectedPriorities, actualPriorities);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByStatusAscending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);
        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task D",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(-1),
                Status = StatusEnum.PastDue
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Status",
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedStatuses = new[]
            {
                 StatusEnum.PastDue, StatusEnum.Waiting, StatusEnum.InProgress, StatusEnum.Completed
            };

            var actualStatuses = result.Items
                .Select(task => task.Status)
                .ToArray();

            Assert.Equal(expectedStatuses, actualStatuses);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByStatusDescending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);
        var identifier = Guid.NewGuid().ToString("N");

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = DateTime.UtcNow.AddDays(5),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = DateTime.UtcNow.AddDays(6),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(7),
                Status = StatusEnum.Completed
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task D",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = DateTime.UtcNow.AddDays(-1),
                Status = StatusEnum.PastDue
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "Status",
                Descending = true
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedStatuses = new[]
            {
               StatusEnum.Completed, StatusEnum.InProgress, StatusEnum.Waiting, StatusEnum.PastDue
            };

            var actualStatuses = result.Items
                .Select(task => task.Status)
                .ToArray();

            Assert.Equal(expectedStatuses, actualStatuses);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByLimitDateAscending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);
        var identifier = Guid.NewGuid().ToString("N");

        var baseDate = new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc);

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = baseDate.AddDays(5),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = baseDate.AddDays(3),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = baseDate.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "LimitDate",
                Descending = false
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedLimitDates = tasks
                .Select(task => task.LimitDate)
                .OrderBy(date => date)
                .ToArray();

            var actualLimitDates = result.Items
                .Select(task => task.LimitDate)
                .ToArray();

            Assert.Equal(expectedLimitDates, actualLimitDates);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldSortTasksByLimitDateDescending()
    {
        await using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);
        var identifier = Guid.NewGuid().ToString("N");

        var baseDate = new DateTime(2027, 1, 15, 12, 0, 0, DateTimeKind.Utc);

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task A",
                Description = "Integration test",
                Priority = PriorityEnum.High,
                LimitDate = baseDate.AddDays(5),
                Status = StatusEnum.InProgress
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task B",
                Description = "Integration test",
                Priority = PriorityEnum.Medium,
                LimitDate = baseDate.AddDays(3),
                Status = StatusEnum.Waiting
            },
            new()
            {
                Id = Guid.NewGuid(),
                Name = $"{identifier}-Task C",
                Description = "Integration test",
                Priority = PriorityEnum.Low,
                LimitDate = baseDate.AddDays(7),
                Status = StatusEnum.Completed
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Name = identifier,
                PageNumber = 1,
                PageSize = 10,
                SortBy = "LimitDate",
                Descending = true
            };

            var result = await repository.GetTasksAsync(filter);

            var expectedLimitDates = tasks
                .Select(task => task.LimitDate)
                .OrderByDescending(date => date)
                .ToArray();

            var actualLimitDates = result.Items
                .Select(task => task.LimitDate)
                .ToArray();

            Assert.Equal(expectedLimitDates, actualLimitDates);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldUseIdAsSecondarySortCriteria()
    {
        // Arrange 
        using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Name = "Task C",
                Priority = PriorityEnum.High,
                Status = StatusEnum.Waiting,
                LimitDate = new DateTime(2027, 1, 10)
            },
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Name = "Task A",
                Priority = PriorityEnum.High,
                Status = StatusEnum.Waiting,
                LimitDate = new DateTime(2027, 1, 10)
            },
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                Name = "Task B",
                Priority = PriorityEnum.High,
                Status = StatusEnum.Waiting,
                LimitDate = new DateTime(2027, 1, 10)
            }   
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Priority = PriorityEnum.High,
                SortBy = "Priority",
                Descending = false,
                PageNumber = 1,
                PageSize = 10
            };

            // Act

            var result = await repository.GetTasksAsync(filter);

            // Assert
            var expectedIds = tasks
                .Select(t => t.Id)
                .OrderBy(id => id)
                .ToList();

            Assert.Equal(expectedIds, result.Items.Select(t => t.Id));
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }

    [Fact]
    public async Task GetTasksAsync_ShouldMaintainStableSortingAcrossPages()
    {
        // Arrange
        using var connection = TestDataBase.CreateConnection();
        await connection.OpenAsync();

        var repository = new TaskRepository(connection);

        var tasks = new List<TaskModel>
        {
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                Name = "Task C",
                Priority = PriorityEnum.High,
                Status = StatusEnum.Waiting,
                LimitDate = new DateTime(2027, 1, 10)
            },
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                Name = "Task A",
                Priority = PriorityEnum.High,
                Status = StatusEnum.Waiting,
                LimitDate = new DateTime(2027, 1, 10)
            },
            new()
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                Name = "Task B",
                Priority = PriorityEnum.High,
                Status = StatusEnum.Waiting,
                LimitDate = new DateTime(2027, 1, 10)
            }
        };

        try
        {
            foreach (var task in tasks)
                await repository.CreateTaskAsync(task);

            var filter = new TaskFilterModel
            {
                Priority = PriorityEnum.High,
                SortBy = "Priority",
                Descending = false,
                PageNumber = 1,
                PageSize = 2
            };

            //Act
            var firstPage = await repository.GetTasksAsync(filter);

            filter.PageNumber = 2;

            var secondPage = await repository.GetTasksAsync(filter);

            // Assert
            Assert.Equal(new[] { tasks[1].Id, tasks[2].Id }, firstPage.Items.Select(t => t.Id));
            Assert.Equal(new[] { tasks[0].Id }, secondPage.Items.Select(t => t.Id));

            Assert.Equal(3, firstPage.TotalItems);
            Assert.Equal(3, secondPage.TotalItems);
        }
        finally
        {
            foreach (var task in tasks)
                await repository.DeleteTaskAsync(task.Id);
        }
    }
}
