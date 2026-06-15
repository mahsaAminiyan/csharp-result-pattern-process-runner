using ResultPatternProcessRunner.Models;
using ResultPatternProcessRunner.Services;
using System.Text.Json;

namespace ResultPatternProcessRunner
{
    internal static class Program
    {
        public static int Main(string[] args)
        {
            var processResult = new ProcessExecutionResult();
            var exitCode = 0;

            try
            {
                if (args.Length < 1)
                {
                    processResult.Error =
                        ErrorHandler.InvalidRequest(
                            "Usage: ResultPatternProcessRunner.exe \"<ProcessRequestJson>\"");

                    exitCode = 1;
                }
                else
                {
                    var result = ProcessRequest(args[0]);

                    if (!result.IsSuccess)
                    {
                        processResult.Error = result.Error;
                        exitCode = 1;
                    }
                    else
                    {
                        processResult.Output = result.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                processResult.Error = ErrorHandler.ToolRuntimeError(ex);
                exitCode = 1;
            }

            PrintResult(processResult);
            return exitCode;
        }

        public static Result<string> ProcessRequest(string requestJson)
        {
            ProcessRequest? request;

            try
            {
                request = JsonSerializer.Deserialize<ProcessRequest>(
                    requestJson,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (request is null)
                {
                    return Result<string>.Failure(
                        ErrorHandler.InvalidRequest("Request JSON is null or invalid."));
                }

                if (string.IsNullOrWhiteSpace(request.FileName))
                {
                    return Result<string>.Failure(
                        ErrorHandler.InvalidRequest("Process file name is empty."));
                }

                if (string.IsNullOrWhiteSpace(request.WorkingDirectory))
                {
                    return Result<string>.Failure(
                        ErrorHandler.InvalidRequest("Working directory is empty."));
                }

                if (!Directory.Exists(request.WorkingDirectory))
                {
                    return Result<string>.Failure(
                        ErrorHandler.InvalidRequest(
                            $"Working directory '{request.WorkingDirectory}' was not found."));
                }
            }
            catch (JsonException ex)
            {
                return Result<string>.Failure(
                    ErrorHandler.InvalidRequest($"Invalid request JSON: {ex.Message}"));
            }

            var runner = new ExternalProcessRunner();
            return runner.Run(request);
        }

        private static void PrintResult(ProcessExecutionResult processResult)
        {
            var outputJson = JsonSerializer.Serialize(
                processResult,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            Console.WriteLine(outputJson);
        }
    }
}