using System.Text.Json.Serialization;

namespace EternalQuest;

public class SimpleGoal : Goal
{
    [JsonInclude]
    public bool IsDone { get; private set; }

    public SimpleGoal() { }

    public SimpleGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        if (IsDone)
        {
            Console.WriteLine("This goal has already been completed.");
            return 0;
        }

        IsDone = true;
        return Points;
    }

    public override bool IsComplete() => IsDone;

    public override string GetDetailsString()
    {
        string mark = IsDone ? "X" : " ";
        return $"[{mark}] {Name} - {Description} ({Points} points)";
    }

    public override string GetStringRepresentation()
    {
        return $"Simple|{Name}|{Description}|{Points}|{IsDone}";
    }
}
