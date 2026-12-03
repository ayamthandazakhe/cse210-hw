using System;
using System.Collections.Generic;
using System.IO;

static class ActivityTracker
{
    private const string LogFile = "mindfulness_log.txt";

    // Each saved line contains the activity name and its duration in seconds.
    public static void Record(string activityName, int duration)
    {
        File.AppendAllText(LogFile, $"{activityName}|{duration}{Environment.NewLine}");
    }

    public static void ShowDashboard()
    {
        Console.Clear();
        Console.WriteLine("========= PROGRESS DASHBOARD =========");

        int sessions = 0;
        int totalSeconds = 0;
        Dictionary<string, int> counts = new Dictionary<string, int>();

        if (File.Exists(LogFile))
        {
            foreach (string line in File.ReadAllLines(LogFile))
            {
                string[] parts = line.Split('|');
                if (parts.Length != 2 || !int.TryParse(parts[1], out int seconds))
                    continue;

                sessions++;
                totalSeconds += seconds;

                if (!counts.ContainsKey(parts[0]))
                    counts[parts[0]] = 0;

                counts[parts[0]]++;
            }
        }

        if (sessions == 0)
        {
            Console.WriteLine("No completed activities have been saved yet.");
        }
        else
        {
            Console.WriteLine($"Activities completed: {sessions}");
            Console.WriteLine($"Total mindfulness time: {totalSeconds} seconds "
                + $"({totalSeconds / 60} minutes and {totalSeconds % 60} seconds)");
            Console.WriteLine("\nActivity breakdown:");

            foreach (var item in counts)
                Console.WriteLine($"- {item.Key}: {item.Value} session(s)");
        }

        Console.WriteLine("\nYour activity history is saved in mindfulness_log.txt.");
        Console.WriteLine("\nPress Enter to return to the menu.");
        Console.ReadLine();
    }
}
