using Application.Dtos.Requests;
using Application.Services;
using Domain.Common;
using Domain.Enums;
using Domain.Models;
using FluentValidation;
using FluentValidation.Results;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;

namespace TasksManager.Tests.Services;
public class TaskServiceTests
{
    private readonly Mock<ITaskRepository> _repositoryMock;

    private readonly Mock<IValidator<CreateTaskRequest>> _createValidatorMock;
    private readonly Mock<IValidator<UpdateTaskRequest>> _updateValidatorMock;
    private readonly Mock<IValidator<TaskFilterRequest>> _filterValidatorMock;

    private readonly Mock<ILogger<TaskService>> _loggerMock;

    private readonly TaskService _service;

    public TaskServiceTests()
    {
        _repositoryMock = new();
        _createValidatorMock = new();
        _updateValidatorMock = new();
        _filterValidatorMock = new();
        _loggerMock = new();

        _service = new TaskService(
            _repositoryMock.Object,
            _createValidatorMock.Object,
            _updateValidatorMock.Object,
            _loggerMock.Object,
            _filterValidatorMock.Object);
    }

    [Fact]
    public async Task CreateTaskAsync_ValidRequest_ReturnsTaskResponse()
    {
        // Arrange
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Description = "Test Description",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Waiting,
            LimitDate = DateTime.UtcNow.AddDays(7)
        };

        TaskModel? createdTask = null;

        // Configure the validator to always return a successful validation result
        _createValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<CreateTaskRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        // Configure the repository to complete successfully when creating a task
        _repositoryMock
            .Setup(r => r.CreateTaskAsync(It.IsAny<TaskModel>()))
            .Callback<TaskModel>(task => createdTask = task) // Capture the created task
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateTaskAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(request.Name, result.Name);
        Assert.Equal(request.Description, result.Description);
        Assert.Equal(request.Priority.ToString(), result.Priority);
        Assert.Equal(request.Status.ToString(), result.Status);
        Assert.Equal(request.LimitDate, result.LimitDate);
        Assert.NotEqual(Guid.Empty, result.Id);
        Assert.NotNull(createdTask);
        Assert.Equal(result.Id, createdTask.Id); // Verify that the created task has the same Id as the result

        // Verify that the repository was called with the expected TaskModel
        _repositoryMock.Verify(r =>
            r.CreateTaskAsync(It.Is<TaskModel>(t =>
                t.Name == request.Name &&
                t.Description == request.Description &&
                t.Priority == request.Priority &&
                t.Status == request.Status &&
                t.LimitDate == request.LimitDate &&
                t.Id != Guid.Empty)),
            Times.Once);

        // Verify that the validator was called with the expected CreateTaskRequest
        _createValidatorMock.Verify(v =>
                v.ValidateAsync(It.Is<CreateTaskRequest>(r => r.Name == request.Name), 
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CreateTaskAsync_InvalidRequest_ThrowsValidationException()
    {
        // Arrange
        var request = new CreateTaskRequest
        {
            Name = "",
            Description = "",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Waiting,
            LimitDate = DateTime.UtcNow.AddDays(-1)
        };

        var failures = new List<ValidationFailure>
        {
            new ValidationFailure("Name", "Name is required"),
            new ValidationFailure("LimitDate", "LimitDate must be in the future")
        };

        _createValidatorMock
            .Setup(v => v.ValidateAsync(
                It.IsAny<CreateTaskRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        // Act & Assert

        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.CreateTaskAsync(request));

        // Verify that the repository was never called
        _repositoryMock.Verify(r => r.CreateTaskAsync(It.IsAny<TaskModel>()), Times.Never);

        // Verify that the validator was executed
        _createValidatorMock.Verify(
            v => v.ValidateAsync(
                It.IsAny<CreateTaskRequest>(),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task GetTaskByIdAsync_ExistingTask_ReturnsTaskResponse()
    {
        // Arrange
        var id = Guid.CreateVersion7();

        var task = new TaskModel
        {
            Id = id,
            Name = "Test Task",
            Description = "Test Description",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Waiting,
            LimitDate = DateTime.UtcNow.AddDays(5)
        };

        _repositoryMock.Setup(r => r.GetTaskByIdAsync(id))
            .ReturnsAsync(task);

        // Act
        var result = await _service.GetTaskByIdAsync(id);

        // Assert
        Assert.NotNull(result);

        Assert.Equal(task.Id, result.Id);
        Assert.Equal(task.Name, result.Name);
        Assert.Equal(task.Description, result.Description);

        Assert.Equal(task.Priority.ToString(), result.Priority);
        Assert.Equal(task.Status.ToString(), result.Status);

        Assert.Equal(task.LimitDate, result.LimitDate);

        // Verify that the repository was called once with the expected id
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(id), Times.Once);
    }

    [Fact]
    public async Task GetTaskByIdAsync_EmptyGuid_ThrowsArgumentException()
    {
        // Arrange
        var id = Guid.Empty;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.GetTaskByIdAsync(id));

        // Verify that the repository was never called
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetTaskByIdAsync_TaskNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange

        var id = Guid.CreateVersion7();

        // returning a null TaskModel to simulate task not found
        _repositoryMock.Setup(r => r.GetTaskByIdAsync(id))
            .ReturnsAsync((TaskModel?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.GetTaskByIdAsync(id));

        // Verify that the repository was called once with the expected id
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(id), Times.Once);
    }

    [Fact]
    public async Task UpdateTaskAsync_ValidRequest_UpdatesTask()
    {
        // Arrange 

        var request = new UpdateTaskRequest
        {
            Id = Guid.CreateVersion7(),
            Name = "Updated Task",
            Description = "Updated Description",
            Priority = PriorityEnum.Medium,
            Status = StatusEnum.InProgress,
            LimitDate = DateTime.UtcNow.AddDays(10)
        };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(It.IsAny<UpdateTaskRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _repositoryMock
            .Setup(r => r.GetTaskByIdAsync(request.Id))
            .ReturnsAsync(new TaskModel
            {
                Id = request.Id,
                Name = "Old Task",
                Description = "Old Description",
                Priority = PriorityEnum.Low,
                Status = StatusEnum.Waiting,
                LimitDate = DateTime.UtcNow.AddDays(2)
            });

        _repositoryMock
            .Setup(r => r.UpdateTaskAsync(It.IsAny<TaskModel>()))
            .Returns(Task.CompletedTask);

        // Act

        await _service.UpdateTaskAsync(request);

        // Assert

        _updateValidatorMock.Verify(v =>
            v.ValidateAsync(
                It.Is<UpdateTaskRequest>(r => r.Id == request.Id),
                It.IsAny<CancellationToken>()),
            Times.Once);

        _repositoryMock.Verify(r => 
            r.GetTaskByIdAsync(request.Id),
            Times.Once);

        _repositoryMock.Verify(r =>
            r.UpdateTaskAsync(It.Is<TaskModel>(t =>
                t.Id == request.Id &&
                t.Name == request.Name &&
                t.Description == request.Description &&
                t.Priority == request.Priority &&
                t.Status == request.Status &&
                t.LimitDate == request.LimitDate)),
            Times.Once);
    }

    [Fact]
    public async Task UpdateTaskAsync_InvalidRequest_ThrowsValidationException()
    {
        // Arrange

        var request = new UpdateTaskRequest
        {
            Id = Guid.CreateVersion7(),
            Name = "",
            Description = "",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Waiting,
            LimitDate = DateTime.UtcNow.AddDays(-1)
        };

        var failures = new List<ValidationFailure>
        {
            new ValidationFailure("Name", "Name is required")
        };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(
                It.IsAny<UpdateTaskRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() =>
            _service.UpdateTaskAsync(request));

        // Verify that the validator was executed once
        _updateValidatorMock.Verify(
            v => v.ValidateAsync(
                It.IsAny<UpdateTaskRequest>(),
                It.IsAny<CancellationToken>()),
            Times.Once);

        // Verify that the repository was never called
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(It.IsAny<Guid>()), Times.Never);
        _repositoryMock.Verify(r => r.UpdateTaskAsync(It.IsAny<TaskModel>()), Times.Never);
    }

    [Fact]
    public async Task UpdateTaskAsync_EmptyGuid_ThrowsValidationException()
    {
        // Arrange
        var request = new UpdateTaskRequest
        {
            Id = Guid.Empty,
            Name = "Updated Task",
            Description = "Updated description",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Waiting,
            LimitDate = DateTime.UtcNow.AddDays(7)
        };

        var failures = new List<ValidationFailure>
        {
            new ValidationFailure("Id", "Task ID cannot be empty.")
        };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(
                It.IsAny<UpdateTaskRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => _service.UpdateTaskAsync(request));

        // Verify that the repository was never called and the validator was executed once
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(It.IsAny<Guid>()), Times.Never);
        _repositoryMock.Verify(r => r.UpdateTaskAsync(It.IsAny<TaskModel>()), Times.Never);

        _updateValidatorMock.Verify(v => 
            v.ValidateAsync(It.IsAny<UpdateTaskRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateTaskAsync_TaskNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange

        var request = new UpdateTaskRequest
        {
            Id = Guid.CreateVersion7(),
            Name = "Updated Task",
            Description = "Updated description",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Waiting,
            LimitDate = DateTime.UtcNow.AddDays(7)
        };

        _updateValidatorMock
            .Setup(v => v.ValidateAsync(
                It.IsAny<UpdateTaskRequest>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _repositoryMock
            .Setup(r => r.GetTaskByIdAsync(request.Id))
            .ReturnsAsync((TaskModel?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateTaskAsync(request));

        // Verify that the repository was queried once.
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(request.Id), Times.Once);

        // Verify that the task was never updated.
        _repositoryMock.Verify(r => r.UpdateTaskAsync(It.IsAny<TaskModel>()), Times.Never);
    }

    [Fact]
    public async Task DeleteTaskAsync_ExistingTask_DeletesTask()
    {
        // Arrange 
        var id = Guid.CreateVersion7();

        var task = new TaskModel
        {
            Id = id,
            Name = "Test Task",
            Description = "Test Description",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Waiting,
            LimitDate = DateTime.UtcNow.AddDays(5)
        };

        _repositoryMock.Setup(r => r.GetTaskByIdAsync(id))
            .ReturnsAsync(task);

        _repositoryMock.Setup(r => r.DeleteTaskAsync(id))
            .Returns(Task.CompletedTask);

        // Act
        await _service.DeleteTaskAsync(id);

        // Assert
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(id), Times.Once);

        _repositoryMock.Verify(r => r.DeleteTaskAsync(id), Times.Once);
    }

    [Fact]
    public async Task DeleteTaskAsync_EmptyGuid_ThrowsArgumentException()
    {
        // Arrange 
        var id = Guid.Empty;

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.DeleteTaskAsync(id));

        // Verify that the repository was never called
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(It.IsAny<Guid>()), Times.Never);

        _repositoryMock.Verify(r => r.DeleteTaskAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task DeleteTaskAsync_TaskNotFound_ThrowsKeyNotFoundException()
    {
        // Arrange
        var id = Guid.CreateVersion7();

        _repositoryMock.Setup(r => r.GetTaskByIdAsync(id))
            .ReturnsAsync((TaskModel?)null);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteTaskAsync(id));

        // Verify that the repository was queried once and the task was never deleted
        _repositoryMock.Verify(r => r.GetTaskByIdAsync(id), Times.Once);

        _repositoryMock.Verify(r => r.DeleteTaskAsync(It.IsAny<Guid>()), Times.Never);
    }

    [Fact]
    public async Task GetTasksAsync_ValidRequest_ReturnsPaginatedResult()
    {
        // Arrange
        var limitDate = DateTime.UtcNow.AddDays(7);

        var request = new TaskFilterRequest
        {
            PageNumber = 1,
            PageSize = 10,
            Name = "Estudar .NET",
            Priority = PriorityEnum.High,
            Status = StatusEnum.Completed,
            LimitDate = limitDate,
            SortBy = "LimitDate",
            Descending = true
        };

        var tasks = new List<TaskModel>
        {
            new TaskModel
            {
                Id = Guid.CreateVersion7(),
                Name = "Task 1",
                Description = "Description 1",
                Priority = PriorityEnum.High,
                Status = StatusEnum.Waiting,
                LimitDate = DateTime.UtcNow.AddDays(5)
            },
            new TaskModel
            {
                Id = Guid.CreateVersion7(),
                Name = "Task 2",
                Description = "Description 2",
                Priority = PriorityEnum.Medium,
                Status = StatusEnum.InProgress,
                LimitDate = DateTime.UtcNow.AddDays(10)
            }
        };

        _filterValidatorMock.Setup(v => v.ValidateAsync(It.IsAny<TaskFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult());

        _repositoryMock.Setup(r => r.GetTasksAsync(It.IsAny<TaskFilterModel>()))
            .ReturnsAsync(new PaginatedResult<TaskModel>
            {
                PageNumber = 1,
                PageSize = 10,
                TotalItems = 2,
                TotalPages = 1,
                Items = tasks
            });

        // Act
        var result = await _service.GetTasksAsync(request);


        // Assert

        // Verify that the repository was called once
        _repositoryMock.Verify(r =>
            r.GetTasksAsync(
                It.Is<TaskFilterModel>(filter =>
                    filter.PageNumber == request.PageNumber &&
                    filter.PageSize == request.PageSize &&
                    filter.Name == request.Name &&
                    filter.Priority == request.Priority &&
                    filter.Status == request.Status &&
                    filter.LimitDate == request.LimitDate &&
                    filter.SortBy == request.SortBy &&
                    filter.Descending == request.Descending)),
            Times.Once);

        Assert.NotNull(result);
        Assert.Equal(1, result.PageNumber);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(2, result.TotalItems);
        Assert.Equal(1, result.TotalPages);
        Assert.Equal(2, result.Items.Count);

        Assert.Contains(result.Items, t => t.Name == "Task 1");
        Assert.Contains(result.Items, t => t.Name == "Task 2");

        // Verify that the validator was called once
        _filterValidatorMock.Verify(v => v.ValidateAsync(It.IsAny<TaskFilterRequest>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetTasksAsync_InvalidRequest_ThrowsValidationException()
    {
        // Arrange
        var request = new TaskFilterRequest
        {
            PageNumber = 0,
            PageSize = 10
        };

        var failures = new List<ValidationFailure>
        {
            new ValidationFailure("PageNumber", "PageNumber must be greater than zero.")
        };

        _filterValidatorMock.
            Setup(v => v.ValidateAsync(It.IsAny<TaskFilterRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new ValidationResult(failures));

        // Act & Assert
        await Assert.ThrowsAsync<ValidationException>(() => _service.GetTasksAsync(request));

        // Verify that the validator was called once and the repository was never called
        _filterValidatorMock.Verify(v => v.ValidateAsync(It.IsAny<TaskFilterRequest>(), It.IsAny<CancellationToken>()), Times.Once);

        _repositoryMock.Verify(r => r.GetTasksAsync(It.IsAny<TaskFilterModel>()), Times.Never);
    }
}
