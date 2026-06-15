
namespace ResultPatternProcessRunner.Models
{
    public sealed class ProcessRequest
    {
        public string FileName { get; }
        public string Arguments { get; }
        public string WorkingDirectory { get; }

        public ProcessRequest(
            string fileName,
            string arguments,
            string workingDirectory)
        {
            FileName = fileName;
            Arguments = arguments;
            WorkingDirectory = workingDirectory;
        }
    }
}

