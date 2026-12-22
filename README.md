# Emergency Tasks

A small full-stack app for an emergency call center: a list of open tasks, each with a priority from 1 to 5 and a location, plus a view of the urgent ones that still need handling.

![The task list: urgent tasks (priority 5) are highlighted, with a form for adding a new task](docs/tasks.png)

## Features

- List all tasks, and open a single task by its ID
- **Urgent view:** tasks with priority 5 that haven't been handled yet, filtered on the server
- Create a task. The server sets the creation time, and the response points to the new task's URL (`201 Created`)
- Five seed tasks are created with the database, so the app has data from the first run

## API

| Method | Route | Description |
|---|---|---|
| GET | `/api/Tasks` | All tasks |
| GET | `/api/Tasks/pending-priority5` | Unhandled tasks with priority 5 |
| GET | `/api/Tasks/{id}` | A single task |
| POST | `/api/Tasks` | Create a task |

## Run it

Requirements: .NET 9 SDK, SQL Server LocalDB, Node.js and the Angular CLI.

```bash
# Server: https://localhost:7124
cd WebApplication1
dotnet ef database update
dotnet run --launch-profile https

# Client: http://localhost:4200
cd app-claient
npm install
ng serve
```

## Tech stack

ASP.NET Core 9 Web API · Entity Framework Core (SQL Server, migrations, seed data) · Angular 17
