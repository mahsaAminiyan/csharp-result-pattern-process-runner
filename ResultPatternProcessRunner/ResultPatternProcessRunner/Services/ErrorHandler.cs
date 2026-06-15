using ResultPatternProcessRunner.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ResultPatternProcessRunner.Services
{
    public sealed class ErrorHandler
    {
        private static ToolError Fail(string kind, string message)
        {
            return new ToolError(kind, message);
        }

        public static ToolError InvalidRequest(string message)
            => Fail("invalid_request", message);

        public static ToolError ToolRuntimeError(string message)
            => Fail("tool_runtime_error", message);
        public static ToolError ToolRuntimeError(Exception ex)
            => Fail("tool_runtime_error", ex.Message);
    }
}
