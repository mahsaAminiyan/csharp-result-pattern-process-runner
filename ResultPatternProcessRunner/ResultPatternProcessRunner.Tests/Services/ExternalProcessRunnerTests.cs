using ResultPatternProcessRunner.Models;
using ResultPatternProcessRunner.Services;
using Xunit;

namespace ResultPatternProcessRunner.Tests.Services
{
    public class ExternalProcessRunnerTests
    {
        [Fact]
        public void Run_ShouldFail_WhenFileNameIsEmpty()
        {
            // Arrange
            var runner = new ExternalProcessRunner();

            var request = new ProcessRequest(
                fileName: "",
                arguments: "--version",
                workingDirectory: Directory.GetCurrentDirectory()
            );

            // Act
            var result = runner.Run(request);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Value);
            Assert.NotNull(result.Error);
            Assert.Equal("invalid_request", result.Error.Kind);
            Assert.Equal("Process file name cannot be empty.", result.Error.Message);
        }

        [Fact]
        public void Run_ShouldFail_WhenWorkingDirectoryDoesNotExist()
        {
            // Arrange
            var runner = new ExternalProcessRunner();

            var request = new ProcessRequest(
                fileName: "dotnet",
                arguments: "--version",
                workingDirectory: @"C:\folder-that-does-not-exist-12345"
            );

            // Act
            var result = runner.Run(request);

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Null(result.Value);
            Assert.NotNull(result.Error);
            Assert.Equal("invalid_request", result.Error.Kind);
            Assert.Contains("Working directory was not found", result.Error.Message);
        }

        [Fact]
        public void Run_ShouldSucceed_ForDotnetVersion()
        {
            // Arrange
            var runner = new ExternalProcessRunner();

            var request = new ProcessRequest(
                fileName: "dotnet",
                arguments: "--version",
                workingDirectory: Directory.GetCurrentDirectory()
            );

            // Act
            var result = runner.Run(request);

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Value);
            Assert.Null(result.Error);
            Assert.Matches(@"\d+\.\d+", result.Value);
        }
    }
}