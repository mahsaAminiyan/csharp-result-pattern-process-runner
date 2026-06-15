# C# Result Pattern Process Runner

C# Result Pattern example with external process execution, structured errors, and unit tests.

## Why I Built This Project

Recently, I worked on a project where errors could happen in different parts and at different levels of the application. Depending on the error, the system also had to react in different ways.

At first, as a junior developer, I thought the possible solution was to create many custom exceptions for different error cases. However, as the project grew, I had to handle many exceptions coming from different classes and methods. It became difficult to catch them all correctly and return clear error messages.

After reading and researching more about error handling, I learned that exceptions should not be used for every kind of error. Exceptions are useful for unexpected problems, but many errors are expected and predictable. For example, invalid input, missing files, wrong paths, or incorrect user requests are not always unexpected system failures.

For these expected errors, it is often better to return a clear result instead of throwing an exception.

This led me to the **Result Pattern**.

The Result Pattern makes success and failure explicit. A method can return either a successful value or a structured error. This makes the code easier to read, easier to test, and easier to maintain.

In this project, I created a small external process runner as an example to show how the Result Pattern can be used in C# for structured error handling.

## How It Works

This project is a small C# console application that runs an external process and returns the result as JSON.

The application receives one JSON argument from the command line. The JSON contains:

- `fileName`: the process or command to run
- `arguments`: the arguments passed to that process
- `workingDirectory`: the directory where the process should run

Example:

```cmd
dotnet run -- "{\"fileName\":\"dotnet\",\"arguments\":\"--version\",\"workingDirectory\":\".\"}"
```

This command tells the application to run:

```cmd
dotnet --version
```

If the process runs successfully, the output is returned in the `Output` field.

```json
{
  "IsSuccess": true,
  "Output": "9.0.300\r\n",
  "Error": null
}
```

If something goes wrong, a structured error is returned in the `Error` field.

Example with an unknown process:

```cmd
dotnet run -- "{\"fileName\":\"Unknown\",\"arguments\":\"--version\",\"workingDirectory\":\".\"}"
```

Example error output:

```json
{
  "IsSuccess": false,
  "Output": null,
  "Error": {
    "kind": "tool_runtime_error",
    "message": "An error occurred trying to start process 'Unknown' with working directory '.'. The system cannot find the file specified."
  }
}
```
