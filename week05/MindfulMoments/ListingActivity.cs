using System;
using System.Collections.Generic;
using System.Diagnostics;

class ListingActivity : Activity
{
    private readonly List<string> _prompts = new List<string>
    {
        "Who are people that you appreciate?",
        "What are you grateful for in your life?",
        "Who has made a positive difference in your week?",
        "What are some things you are good at?",
        "What small things make your day better?",
        "What are some goals you have achieved?"
    };

    private readonly Random _random = new Random();

    public ListingActivity()
        : base("Listing Activity",
               "List as many answers as you can. Do not overthink your answers.")
    {
    }

    protected override void PerformActivity()
    {
        string prompt = _prompts[_random.Next(_prompts.Count)];
        Console.WriteLine($"\nLIST PROMPT: {prompt}");
        Console.WriteLine("You will have a short preparation countdown.");
        ShowCountdown(5);

        Console.WriteLine("\nStart listing! Type one answer and press Enter.");
        Console.WriteLine("Press Enter on an empty line when you are finished.");
        int count = 0;
        Stopwatch timer = Stopwatch.StartNew();
        int totalSeconds = Duration * 60;

        while (timer.Elapsed.TotalSeconds < totalSeconds)
        {
            double remaining = totalSeconds - timer.Elapsed.TotalSeconds;
            Console.Write($"Answer {count + 1} (about {Math.Max(0, (int)remaining)} seconds left): ");
            string answer = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(answer))
            {
                if (count > 0)
                    break;

                Console.WriteLine("Try entering at least one answer.");
                continue;
            }

            count++;
        }

        Console.WriteLine($"\nYou listed {count} item(s). Every answer is a step toward awareness.");
    }
}
