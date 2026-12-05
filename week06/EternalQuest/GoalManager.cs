using System.Text.Json;

namespace EternalQuest;

public class GoalManager
{
    private readonly List<Goal> _goals = new();
    private int _score;

    private const string SaveFile = "eternal_quest.json";

    public int Score => _score;
    public IReadOnlyList<Goal> Goals => _goals.AsReadOnly();

    public void Start()
    {
        Console.WriteLine("====================================");
        Console.WriteLine("          ETERNAL QUEST");
        Console.WriteLine("====================================");
        Console.WriteLine("A little progress every day becomes a great achievement.\n");

        if (File.Exists(SaveFile))
        {
            Console.Write("A saved quest was found. Load it? (y/n): ");
            string answer = Console.ReadLine()?.Trim().ToLower() ?? "n";

            if (answer == "y" || answer == "yes")
            {
                LoadGoals();
            }
        }

        bool running = true;

        while (running)
        {
            DisplayPlayerInfo();
            Console.WriteLine("\nMAIN MENU");
            Console.WriteLine("1. Create a new goal");
            Console.WriteLine("2. Record an event");
            Console.WriteLine("3. Show my goals");
            Console.WriteLine("4. Save my quest");
            Console.WriteLine("5. Load my quest");
            Console.WriteLine("6. View achievements");
            Console.WriteLine("7. Quit");
            Console.Write("Choose an option: ");

            switch (Console.ReadLine())
            {
                case "1":
                    CreateGoal();
                    break;
                case "2":
                    RecordEvent();
                    break;
                case "3":
                    ListGoalDetails();
                    break;
                case "4":
                    SaveGoals();
                    break;
                case "5":
                    LoadGoals();
                    break;
                case "6":
                    DisplayAchievements();
                    break;
                case "7":
                    SaveGoals();
                    Console.WriteLine("Your quest has been saved. Keep going, hero!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Please choose a number from 1 to 7.");
                    break;
            }
        }
    }

    private void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;
        Console.WriteLine($"\n⭐ Score: {_score} points | Level: {level} | Rank: {GetRank(level)}");
    }

    private static string GetRank(int level)
    {
        return level switch
        {
            >= 10 => "Legend",
            >= 7 => "Champion",
            >= 4 => "Adventurer",
            _ => "Quest Beginner"
        };
    }

    private void CreateGoal()
    {
        Console.WriteLine("\nCREATE A GOAL");
        Console.WriteLine("1. Simple goal (complete once)");
        Console.WriteLine("2. Eternal goal (repeat as many times as you want)");
        Console.WriteLine("3. Checklist goal (complete a set number of times)");
        Console.Write("Goal type: ");
        string type = Console.ReadLine() ?? "";

        string name = ReadRequiredText("Goal name: ");
        string description = ReadRequiredText("Short description: ");
        int points = ReadPositiveInt("Points earned for each event: ");

        switch (type)
        {
            case "1":
                _goals.Add(new SimpleGoal(name, description, points));
                break;
            case "2":
                _goals.Add(new EternalGoal(name, description, points));
                break;
            case "3":
                int target = ReadPositiveInt("How many times must this goal be completed? ");
                int bonus = ReadNonNegativeInt("Bonus points for reaching the target: ");
                _goals.Add(new ChecklistGoal(name, description, points, target, bonus));
                break;
            default:
                Console.WriteLine("Invalid goal type. No goal was created.");
                return;
        }

        Console.WriteLine("Goal created successfully!");
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You have no goals yet. Create a goal first.");
            return;
        }

        Console.WriteLine("\nWhich goal did you accomplish?");
        ListGoalNames();

        int choice = ReadPositiveInt("Enter the goal number: ");
        if (choice < 1 || choice > _goals.Count)
        {
            Console.WriteLine("That goal number does not exist.");
            return;
        }

        _lastScoreBeforeEvent = _score;
        int earned = _goals[choice - 1].RecordEvent();
        _score += earned;

        if (earned > 0)
        {
            Console.WriteLine($"Quest recorded! You earned {earned} points.");
            Console.WriteLine($"Your new score is {_score} points.");
            CheckAchievements();
        }
    }

    private void ListGoalNames()
    {
        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].Name}");
        }
    }

    private void ListGoalDetails()
    {
        Console.WriteLine("\nYOUR QUEST GOALS");
        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_goals[i].GetDetailsString()}");
        }

        Console.WriteLine($"\nTotal score: {_score} points");
    }

    private void DisplayAchievements()
    {
        int level = (_score / 500) + 1;
        Console.WriteLine("\n🏆 ACHIEVEMENT HALL");
        Console.WriteLine($"{(_score >= 100 ? "[UNLOCKED]" : "[LOCKED]")} First Steps - Earn 100 points");
        Console.WriteLine($"{(_score >= 500 ? "[UNLOCKED]" : "[LOCKED]")} Rising Hero - Earn 500 points");
        Console.WriteLine($"{(_score >= 1000 ? "[UNLOCKED]" : "[LOCKED]")} Quest Champion - Earn 1,000 points");
        Console.WriteLine($"{(_score >= 2500 ? "[UNLOCKED]" : "[LOCKED]")} Eternal Legend - Earn 2,500 points");
        Console.WriteLine($"Current level: {level} ({GetRank(level)})");
    }

    private void CheckAchievements()
    {
        if (_lastScoreBeforeEvent < 100 && _score >= 100)
            Console.WriteLine("🏅 Achievement unlocked: First Steps!");
        if (_score >= 500 && _lastScoreBeforeEvent < 500)
            Console.WriteLine("🏆 Achievement unlocked: Rising Hero!");
        if (_score >= 1000 && _lastScoreBeforeEvent < 1000)
            Console.WriteLine("🏆 Achievement unlocked: Quest Champion!");
        if (_score >= 2500 && _lastScoreBeforeEvent < 2500)
            Console.WriteLine("🏆 Achievement unlocked: Eternal Legend!");
    }

    private int _lastScoreBeforeEvent;

    public void SaveGoals()
    {
        try
        {
            var saveData = new SaveData
            {
                Score = _score,
                Goals = _goals
            };

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(saveData, options);
            File.WriteAllText(SaveFile, json);
            Console.WriteLine($"Quest saved successfully to {SaveFile}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not save your quest: {ex.Message}");
        }
    }

    public void LoadGoals()
    {
        try
        {
            if (!File.Exists(SaveFile))
            {
                Console.WriteLine("No saved quest file was found.");
                return;
            }

            string json = File.ReadAllText(SaveFile);
            SaveData? saveData = JsonSerializer.Deserialize<SaveData>(json);

            if (saveData == null)
            {
                Console.WriteLine("The save file could not be read.");
                return;
            }

            _score = saveData.Score;
            _goals.Clear();
            _goals.AddRange(saveData.Goals);
            Console.WriteLine("Your quest has been loaded successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Could not load your quest: {ex.Message}");
        }
    }

    private static string ReadRequiredText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Console.ReadLine()?.Trim() ?? "";
            if (!string.IsNullOrWhiteSpace(value))
                return value;

            Console.WriteLine("This field cannot be empty.");
        }
    }

    private static int ReadPositiveInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value > 0)
                return value;

            Console.WriteLine("Please enter a whole number greater than zero.");
        }
    }

    private static int ReadNonNegativeInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int value) && value >= 0)
                return value;

            Console.WriteLine("Please enter zero or a positive whole number.");
        }
    }

    public class SaveData
    {
        public int Score { get; set; }
        public List<Goal> Goals { get; set; } = new();
    }
}
