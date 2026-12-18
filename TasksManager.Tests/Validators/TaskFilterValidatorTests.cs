using Application.Dtos.Requests;
using Application.Validators;
using FluentValidation.TestHelper;

namespace TasksManager.Tests.Validators;


public class TaskFilterValidatorTests
{
    private readonly TaskFilterValidator _validator;

    public TaskFilterValidatorTests()
    {
        _validator = new TaskFilterValidator();
    }

    [Fact]
    public void Validate_PageNumberZero_ShouldHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 0, PageSize = 10, SortBy = "Name" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageNumber);
    }

    [Fact]
    public void Validate_PageNumberValid_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 10, SortBy = "Name" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.PageNumber);
    }

    [Fact]
    public void Validate_PageSizeZero_ShouldHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 0, SortBy = "Name" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Validate_PageSizeMinimum_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 1, SortBy = "Name" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Validate_PageSizeMaximum_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 100, SortBy = "Name" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Validate_PageSizeAboveMaximum_ShouldHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 101, SortBy = "Name" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldHaveValidationErrorFor(x => x.PageSize);
    }

    [Fact]
    public void Validate_SortByName_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 10, SortBy = "Name" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_SortByPriority_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 10, SortBy = "Priority" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_SortByStatus_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 10, SortBy = "Status" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_SortByLimitDate_ShouldNotHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 10, SortBy = "LimitDate" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.SortBy);
    }

    [Fact]
    public void Validate_SortByInvalidColumn_ShouldHaveValidationError()
    {
        // Arrange
        var request = new TaskFilterRequest { PageNumber = 1, PageSize = 10, SortBy = "InvalidColumn" };

        // Act
        var result = _validator.TestValidate(request);
        
        // Assert
        result.ShouldHaveValidationErrorFor(x => x.SortBy)
            .WithErrorMessage("Invalid sort column.");
    }

    [Fact]
    public void Validate_SortByOmitted_ShouldUsePriorityAsDefault()
    {
        // Arrange
        var request = new TaskFilterRequest
        {
            PageNumber = 1,
            PageSize = 10
        };

        // Act
        var result = _validator.TestValidate(request);

        // Assert
        Assert.Equal("Priority", request.SortBy);
        result.ShouldNotHaveValidationErrorFor(x => x.SortBy);
    }
}
