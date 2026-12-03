using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading;

class ListingActivity : Activity
{
    private List<string> _prompts;

    public ListingActivity()
        : base("Listing Activity",
            "Reflect on the good things in your life. List as many responses as you can to the prompt.")
    {
        _prompts = new List<string>
        {
            "Who are people that you appreciate?",
            "What are things that make you happy?",
            "Who are people that you have helped?",
            "What are things you are grateful for?",
            "Who are people that have taught you something valuable?",
            "What are positive qualities you possess?",
            "What are things that make you feel peaceful?",
            "Who are people that have encouraged you?",
            "What are things you have accomplished?",
            "What are ways you can serve others?"
        };
    }

    protected override void DoActivity()
    {
        Console.WriteLine("\nPrompt: " + _prompts[Random.Shared.Next(_prompts.Count)]);
        Console.WriteLine("\nStarting in:");
        Countdown(5);
        Console.WriteLine("\nType a response and press Enter. The timer will stop input when time is up.\n");

        Stopwatch timer = Stopwatch.StartNew();
        int count = 0;
        StringBuilder entry = new StringBuilder();

        while (timer.Elapsed.TotalSeconds < _duration)
        {
            if (Console.KeyAvailable)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                {
                    if (entry.Length > 0)
                    {
                        count++;
                        entry.Clear();
                        Console.WriteLine();
                    }
                }
                else if (key.Key == ConsoleKey.Backspace)
                {
                    if (entry.Length > 0)
                    {
                        entry.Remove(entry.Length - 1, 1);
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    entry.Append(key.KeyChar);
                    Console.Write(key.KeyChar);
                }
            }
            else
            {
                Thread.Sleep(40);
            }
        }

        if (entry.Length > 0)
            count++;

        Console.WriteLine("\n\nTime is up! You listed " + count + " item(s).");
    }
}
