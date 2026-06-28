# Test Results

The project includes NUnit tests covering the main security requirements.

## Test coverage

- Input validation tests
- SQL injection prevention tests
- XSS encoding tests
- Authentication tests
- Authorization/RBAC tests
- Secure comment rendering tests

## Test command

```bash
dotnet test
```

## Execution note

The tests were generated for execution with the .NET SDK and NUnit. In this sandbox environment, the `dotnet` command was not available, so the tests could not be executed here. Before submitting the GitHub repository, run `dotnet test` locally in Visual Studio, VS Code, or a terminal with the .NET SDK installed.

## Expected result

All tests should pass after restoring the NUnit packages.
