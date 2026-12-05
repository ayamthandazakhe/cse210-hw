using System.Text.Json.Serialization;

namespace EternalQuest;

// The base class contains information and behavior shared by every goal.
// The derived classes override the methods to provide different goal behavior.
[JsonPolymorphic(TypeDiscriminatorPropertyName = "goalType")]
[JsonDerivedType(typeof(SimpleGoal), "simple")]
[JsonDerivedType(typeof(EternalGoal), "eternal")]
[JsonDerivedType(typeof(ChecklistGoal), "checklist")]
public abstract class Goal
{
    [JsonInclude]
    public string Name { get; private set; } = "";

    [JsonInclude]
    public string Description { get; private set; } = "";

    [JsonInclude]
    public int Points { get; private set; }

    protected Goal() { }

    protected Goal(string name, string description, int points)
    {
        Name = name;
        Description = description;
        Points = points;
    }

    // Each goal type decides what happens when the user records an event.
    public abstract int RecordEvent();

    public abstract bool IsComplete();

    public abstract string GetDetailsString();

    public virtual string GetStringRepresentation()
    {
        return $"{Name} ({Description})";
    }
}
