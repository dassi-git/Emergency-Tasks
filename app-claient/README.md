# Task Manager - Angular Client

## Setup

```bash
npm install
npm start
```

Application runs on http://localhost:4200

## Features

- Display all tasks in a table
- Filter critical tasks (priority 5)
- Conditional styling for high priority tasks
- Add new tasks via form

## Project Structure

```
src/app/
├── models/task.model.ts
├── services/task.service.ts
├── app.component.ts
├── app.component.html
└── app.component.css
```

## API Configuration

Server URL: `https://localhost:7124`

Endpoints:
- GET `/api/Tasks`
- GET `/api/Tasks/pending-priority5`
- POST `/api/Tasks`
