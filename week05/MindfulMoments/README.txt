MINDFUL MOMENTS - W05 MINDFULNESS PROGRAM

Files:
- Program.cs: Main menu and session statistics.
- Activity.cs: Abstract base class with shared data and behaviours.
- BreathingActivity.cs: Guided breathing activity.
- ReflectingActivity.cs: Reflection prompts and questions.
- ListingActivity.cs: Timed listing activity.
- GratitudeActivity.cs: Bonus fourth activity.
- SessionLogger.cs: Saves completed sessions to session-log.txt.
- MindfulMoments.csproj: C# project configuration.

HOW TO RUN IN VS CODE
1. Install the .NET SDK and the C# extension for VS Code.
2. Open this MindfulMoments folder in VS Code.
3. Open Terminal > New Terminal.
4. Run: dotnet restore
5. Run: dotnet run

The program creates session-log.txt after an activity is completed.
The activities ask for a duration in minutes (1 to 60).
