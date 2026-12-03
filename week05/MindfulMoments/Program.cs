using System;

class Program
{
    static void Main(string[] args)
    {
        int completedActivities = 0;
        int totalMinutes = 0;
        bool running = true;

        Console.Title = "Mindful Moments";
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("==========================================");
        Console.WriteLine("          MINDFUL MOMENTS");
        Console.WriteLine("     Small pauses. Better moments.");
        Console.WriteLine("==========================================");
        Console.ResetColor();

        while (running)
        {
            Console.WriteLine("\nMAIN MENU");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Gratitude Activity  [BONUS]");
            Console.WriteLine("5. View Session Statistics");
            Console.WriteLine("6. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine() ?? "";

            Activity? activity = null;

            switch (choice)
            {
                case "1":
                    activity = new BreathingActivity();
                    break;
                case "2":
                    activity = new ReflectingActivity();
                    break;
                case "3":
                    activity = new ListingActivity();
                    break;
                case "4":
                    activity = new GratitudeActivity();
                    break;
                case "5":
                    ShowStatistics(completedActivities, totalMinutes);
                    continue;
                case "6":
                    running = false;
                    continue;
                default:
                    Console.WriteLine("Please choose a number from 1 to 6.");
                    continue;
            }

            int minutes = activity.Run();

            if (minutes > 0)
            {
                completedActivities++;
                totalMinutes += minutes;
            }
        }

        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("\nThank you for spending time with Mindful Moments.");
        Console.WriteLine("Remember: taking a small pause is progress.");
        Console.ResetColor();
        ShowStatistics(completedActivities, totalMinutes);
        Console.WriteLine("\nYour activity history is saved in session-log.txt.");
    }

    static void ShowStatistics(int completedActivities, int totalMinutes)
    {
        Console.WriteLine("\n========== YOUR SESSION SUMMARY ==========");
        Console.WriteLine($"Activities completed this session: {completedActivities}");
        Console.WriteLine($"Total planned mindfulness time: {totalMinutes} minute(s)");
        Console.WriteLine("Keep building the habit, one session at a time!");
        Console.WriteLine("==========================================");
    }
}
