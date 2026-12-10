using Application.Dtos.Requests;
using Application.Validators;
using Domain.Enums;
using FluentValidation.TestHelper;

namespace TasksManager.Tests.Validators;

public class CreateTaskValidatorTests
{
    private readonly CreateTaskValidator _validator;

    public CreateTaskValidatorTests()
    {
        _validator = new CreateTaskValidator();
    }

    #region Name

    [Fact]
    public void Validate_NameEmpty_ShouldHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = ""
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NameMaximumLength_ShouldNotHaveValidationErrror()
    {
        var request = new CreateTaskRequest
        {
            Name = new string('A', 150)
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveValidationErrorFor(x => x.Name);
    }

    [Fact]
    public void Validate_NameExceedsMaximumLength_ShouldHaveValidationErrror()
    {
        var request = new CreateTaskRequest
        {
            Name = new string('A', 151)
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    #endregion Name

    #region Description

    [Fact]
    public void Validate_DescriptionNull_ShouldNotHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Description = null
        };
        var result = _validator.TestValidate(request);

        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_DescriptionMaximumLength_ShouldNotHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Description = new string('A', 200)
        };
        
        var result = _validator.TestValidate(request);
        
        result.ShouldNotHaveValidationErrorFor(x => x.Description);
    }

    [Fact]
    public void Validate_DescriptionExceedsMaximumLength_ShouldHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Description = new string('A', 201)
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    #endregion Description

    #region Priority

    [Fact]
    public void Validate_PriorityValid_ShouldNotHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Priority = PriorityEnum.High
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveValidationErrorFor(x => x.Priority);
    }

    [Fact]
    public void Validate_PriorityInvalid_ShouldHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Priority = (PriorityEnum)999
        };
        
        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Priority);
    }

    #endregion Priority

    #region Status

    [Fact]
    public void Validate_StatusValid_ShouldNotHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Status = StatusEnum.Completed
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void Validate_StatusInvalid_ShouldHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test Task",
            Status = (StatusEnum)999
        };
        
        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    #endregion Status

    #region LimitDate

    [Fact]
    public void Validate_LimitDateFuture_ShouldNotHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test task",
            LimitDate = DateTime.UtcNow.AddDays(1)
        };

        var result = _validator.TestValidate(request);

        result.ShouldNotHaveValidationErrorFor(x => x.LimitDate);
    }

    [Fact]
    public void Validate_LimitDatePast_ShouldHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test task",
            LimitDate = DateTime.UtcNow.AddDays(-1)
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.LimitDate);
    }

    [Fact]
    public void Validate_LimitDateCurrentDate_ShouldHaveValidationError()
    {
        var request = new CreateTaskRequest
        {
            Name = "Test task",
            LimitDate = DateTime.UtcNow.AddSeconds(-1)
        };

        var result = _validator.TestValidate(request);

        result.ShouldHaveValidationErrorFor(x => x.LimitDate);
    }

    #endregion LimitDate
}
