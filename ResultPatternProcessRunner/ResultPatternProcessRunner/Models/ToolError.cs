
using System.Text.Json.Serialization;

namespace ResultPatternProcessRunner.Models
{
    public sealed record ToolError(
        [property: JsonPropertyName("kind")]
    string Kind,
        //where we have captured the exception
        [property: JsonPropertyName("message")]
    string Message
    );
}
