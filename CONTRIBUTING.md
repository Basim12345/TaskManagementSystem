# Contributing

1. Create a branch from `main`.
2. Keep backend changes in C# and frontend changes in React/JavaScript.
3. Add or update tests for behavior changes.
4. Verify the project before opening a pull request:

   ```bash
   dotnet test TaskManagement.Tests/TaskManagement.Tests.csproj
   npm test --prefix taskmanagement-frontend -- --watchAll=false
   npm run build:frontend
   ```

5. Do not commit credentials, database files, build output, logs, or IDE metadata.
