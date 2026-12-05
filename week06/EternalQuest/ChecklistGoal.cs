using System.Text.Json.Serialization;

namespace EternalQuest;

public class ChecklistGoal : Goal
{
    [JsonInclude]
    public int AmountCompleted { get; private set; }
    [JsonInclude]
    public int Target { get; private set; }
    [JsonInclude]
    public int Bonus { get; private set; }

    public ChecklistGoal() { }

    public ChecklistGoal(string name, string description, int points, int target, int bonus)
        : base(name, description, points)
    {
        Target = target;
        Bonus = bonus;
    }

    public override int RecordEvent()
    {
        if (IsComplete())
        {
            Console.WriteLine("This checklist goal has already reached its target.");
            return 0;
        }

        AmountCompleted++;
        int earned = Points;

        if (IsComplete())
        {
            earned += Bonus;
            Console.WriteLine($"Target reached! You earned an extra {Bonus} bonus points!");
        }

        return earned;
    }

    public override bool IsComplete() => Target > 0 && AmountCompleted >= Target;

    public override string GetDetailsString()
    {
        string mark = IsComplete() ? "X" : " ";
        return $"[{mark}] {Name} - {Description} ({AmountCompleted}/{Target} times; {Points} points each + {Bonus} bonus)";
    }

    public override string GetStringRepresentation()
    {
        return $"Checklist|{Name}|{Description}|{Points}|{AmountCompleted}|{Target}|{Bonus}";
    }
}
