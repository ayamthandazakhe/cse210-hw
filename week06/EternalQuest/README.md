# W06 Project: Eternal Quest Program

A C# console application for tracking simple, eternal, and checklist goals.

## Requirements
- .NET 10 SDK (or a compatible .NET SDK)
- Visual Studio Code with the C# extension

## Run the program
1. Open this folder in VS Code.
2. Open Terminal > New Terminal.
3. Run:

   ```bash
   dotnet restore
   dotnet run
   ```

## Save data
Choose **Save my quest** from the menu, or choose **Quit**. The program stores data in `eternal_quest.json` in the working folder. Choose **Load my quest** or agree to load it when the program starts.

## Object-oriented design
- `Goal` is an abstract base class.
- `SimpleGoal`, `EternalGoal`, and `ChecklistGoal` inherit from `Goal`.
- Each derived class overrides `RecordEvent`, `IsComplete`, and `GetDetailsString`, demonstrating polymorphism.
- Goal data is kept in properties and managed through class methods.

## Extra features
- Player levels and ranks.
- Achievement milestones.
- Checklist completion bonuses.
- Automatic save when quitting.
