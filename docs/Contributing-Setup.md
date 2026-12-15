# Contributing Setup

## Required Software

The requirements to setup, develop, and build this project are listed below.

### .NET Runtime

.NET SDK 8.0 or newer

- <https://dotnet.microsoft.com/en-us/download/dotnet/8.0>
- See `global.json` file for specific SDK requirements

### Node.js Runtime

- [Node.js](https://nodejs.org/en/download) 20.10.0 or newer
- [NVM for Windows](https://github.com/coreybutler/nvm-windows) to manage multiple installed versions of Node.js
- See `engines` in the solution `package.json` for specific version requirements

### C# Editor

- VS Code
- Visual Studio
- Rider

### Database

SQL Server 2019 or newer compatible database

- [SQL Server Linux](https://learn.microsoft.com/en-us/sql/linux/sql-server-linux-setup?view=sql-server-ver15)
- [Azure SQL Edge](https://learn.microsoft.com/en-us/azure/azure-sql-edge/disconnected-deployment)

### SQL Editor

- MS SQL Server Management Studio
- Azure Data Studio

## Sample Project

### Database Setup

The sample project in `./examples/Kentico.Xperience.MiniProfiler.Sample` is a minimal Xperience by Kentico site.
Its home page runs a few Xperience queries, so the MiniProfiler badge shows their SQL.

1. In `./examples/Kentico.Xperience.MiniProfiler.Sample`, create an empty Xperience by Kentico database
   (see [creating a new database](https://docs.kentico.com/documentation/developers-and-admins/installation)):

   ```powershell
   dotnet tool restore
   dotnet kentico-xperience-dbmanager -- -s <server> -d <database> -a <admin password> --hash-string-salt sal --license-file <license file>
   ```

   The command writes the connection string into `appsettings.json`; do not commit it.

1. Run the sample with `dotnet run` and open <http://localhost:32691>.

## Development Workflow

1. Create a new branch with one of the following prefixes

   - `feat/` - for new functionality
   - `refactor/` - for restructuring of existing features
   - `fix/` - for bugfixes

1. Run `dotnet format` against the `src/Kentico.Xperience.MiniProfiler` project

   > use `dotnet: format` VS Code task.

1. Commit changes, with a commit message preferably following the [Conventional Commits](https://www.conventionalcommits.org/en/v1.0.0/#summary) convention.

1. Once ready, create a PR on GitHub. The PR will need to have all comments resolved and all tests passing before it will be merged.

   - The PR should have a helpful description of the scope of changes being contributed.
   - Include screenshots or video to reflect UX or UI updates
   - Indicate if new settings need to be applied when the changes are merged - locally or in other environments
