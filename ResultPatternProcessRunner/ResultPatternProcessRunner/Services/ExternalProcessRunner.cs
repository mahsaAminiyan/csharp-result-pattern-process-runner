using ResultPatternProcessRunner.Models;
using System.Diagnostics;


namespace ResultPatternProcessRunner.Services
{
    public sealed class ExternalProcessRunner
    {
        public Result<string> Run(ProcessRequest request)
        {
            var validationResult = ValidateRequest(request);

            if (!validationResult.IsSuccess)
            {
                return Result<string>.Failure(validationResult.Error!);
            }

            var processStartInfo = new ProcessStartInfo
            {
                FileName = request.FileName,
                Arguments = request.Arguments,
                WorkingDirectory = request.WorkingDirectory,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true
            };

            return ExecuteProcess(processStartInfo);
        }

        private Result<ProcessRequest> ValidateRequest(ProcessRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.FileName))
            {
                return Result<ProcessRequest>.Failure(
                    ErrorHandler.InvalidRequest("Process file name cannot be empty.")
                );
            }

            if (string.IsNullOrWhiteSpace(request.WorkingDirectory))
            {
                return Result<ProcessRequest>.Failure(
                    ErrorHandler.InvalidRequest("Working directory cannot be empty.")
                );
            }

            if (!Directory.Exists(request.WorkingDirectory))
            {
                return Result<ProcessRequest>.Failure(
                    ErrorHandler.InvalidRequest(
                        $"Working directory was not found: {request.WorkingDirectory}"
                    )
                );
            }

            return Result<ProcessRequest>.Success(request);
        }

        private Result<string> ExecuteProcess(ProcessStartInfo processStartInfo)
        {
            using var process = Process.Start(processStartInfo);

            if (process == null)
            {
                return Result<string>.Failure(
                    ErrorHandler.ToolRuntimeError("Failed to start the external process.")
                );
            }

            string standardOutput = process.StandardOutput.ReadToEnd();
            string standardError = process.StandardError.ReadToEnd();

            process.WaitForExit();

            if (process.ExitCode != 0)
            {
                return Result<string>.Failure(
                    ErrorHandler.ToolRuntimeError(
                        $"External process failed with exit code {process.ExitCode} : {standardError} "
                    )
                );
            }

            return Result<string>.Success(standardOutput);
        }
    }
}

