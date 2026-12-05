using System.Text.Json.Serialization;

namespace EternalQuest;

public class EternalGoal : Goal
{
    [JsonInclude]
    public int TimesRecorded { get; private set; }

    public EternalGoal() { }

    public EternalGoal(string name, string description, int points)
        : base(name, description, points)
    {
    }

    public override int RecordEvent()
    {
        TimesRecorded++;
        return Points;
    }

    // Eternal goals are ongoing, so they are never marked fully complete.
    public override bool IsComplete() => false;

    public override string GetDetailsString()
    {
        return $"[∞] {Name} - {Description} ({Points} points each; recorded {TimesRecorded} time(s))";
    }

    public override string GetStringRepresentation()
    {
        return $"Eternal|{Name}|{Description}|{Points}|{TimesRecorded}";
    }
}
