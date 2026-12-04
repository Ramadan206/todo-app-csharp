# To-Do App (C#)

A simple console To-Do application built with C# as a beginner learning project for GDG Backend Track.

## Features
- Add a new task
- View all tasks
- Mark a task as completed
- Delete a task
- Save and load tasks using a JSON file (`tasks.json`) with `try / catch` error handling

## Project Structure
- `Program.cs`: Console menu and user input handling
- `TodoItem.cs`: Task model (`Id`, `Title`, `IsCompleted`)
- `TodoService.cs`: Task operations and JSON file saving/loading

## How to Run
1. Clone the repository or open the project folder in a terminal.
2. Run the application:
   ```bash
   dotnet run
