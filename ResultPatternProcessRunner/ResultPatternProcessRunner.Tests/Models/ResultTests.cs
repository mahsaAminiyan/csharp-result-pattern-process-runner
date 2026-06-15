using ResultPatternProcessRunner.Models;
using Xunit;

namespace ResultPatternProcessRunner.Tests.Models
{
    public class ResultTests
    {
        [Fact]
        public void Success_ShouldContainValue()
        {
            // Arrange
            var value = "Process completed successfully.";

            // Act
            var result = Result<string>.Success(value);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(value, result.Value);
            Assert.Null(result.Error);
        }

        [Fact]
        public void Failure_ShouldContainError()
        {
            // Arrange
            var error = new ToolError(
                Kind: "invalid_request",
                Message: "Process file name cannot be empty."
            );

            // Act
            var result = Result<string>.Failure(error);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Value);
            Assert.NotNull(result.Error);
            Assert.Equal("invalid_request", result.Error.Kind);
            Assert.Equal("Process file name cannot be empty.", result.Error.Message);
        }
    }
}