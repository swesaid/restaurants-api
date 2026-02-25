using FluentValidation;
using FluentValidation.Results;
using MediatR;
using Moq;
using Restaurants.Application.Behaviors;
using ValidationException = Restaurants.Domain.Exceptions.ValidationException;

namespace Restaurants.Tests.Behaviors;

public class ValidationBehaviorTests
{
    [Fact]

    public async Task Handle_ForNoValidators_CallsNextDelegate()
    {
        //Arrange
        const string successMessage = "Success";
        
        var validators = Enumerable.Empty<IValidator<TestRequest>>();
        var behavior = new ValidationBehavior<TestRequest, string>(validators);
        
        var mockNextDelegate = new Mock<RequestHandlerDelegate<string>>();
        mockNextDelegate.Setup(next => next(TestConstants.EmptyToken))
                        .ReturnsAsync(successMessage);
        //Act
        var result = await behavior.Handle(new TestRequest(), mockNextDelegate.Object, TestConstants.EmptyToken);
        
        //Assert
        Assert.True(result == successMessage);
        mockNextDelegate.Verify(next => next(TestConstants.EmptyToken), Times.Once);
    }

    [Fact]

    public async Task Handle_ForFailedValidation_ThrowsValidationException()
    {
        //Arrange
        var request  = new TestRequest();
        var validationFailures = new[]
        {
            new ValidationFailure("TestProperty", "TestError"),
        };
        
        var result = new ValidationResult(validationFailures);
        var stubValidator = new Mock<IValidator<TestRequest>>();
        
        stubValidator.Setup(v => v.ValidateAsync(It.IsAny<ValidationContext<TestRequest>>(), TestConstants.EmptyToken))
                     .ReturnsAsync(result);
        
        var mockNextDelegate = new Mock<RequestHandlerDelegate<string>>();
        var behavior = new ValidationBehavior<TestRequest, string>(new[] { stubValidator.Object });
        
        //Act, Assert
        
        var exception = await Assert.ThrowsAsync<ValidationException>(async () =>
        {
            await behavior.Handle(request, mockNextDelegate.Object, TestConstants.EmptyToken);
        });
        
        Assert.Multiple(() =>
        {
            Assert.NotEmpty(exception.Errors);
            Assert.All(validationFailures, failure =>
            {
                Assert.Contains(failure.PropertyName, exception.Errors.Keys);
                Assert.Contains(failure.ErrorMessage, exception.Errors[failure.PropertyName]);
            });        
        });
        
        mockNextDelegate.Verify(next => next(TestConstants.EmptyToken), Times.Never);
    }
}