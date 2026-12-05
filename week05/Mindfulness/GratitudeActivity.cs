using System;
using System.Collections.Generic;

class GratitudeActivity : Activity
{
    private readonly List<string> _ideas = new List<string>
    {
        "A person who makes you feel supported",
        "A skill or talent you are happy to have",
        "A place where you feel peaceful",
        "A lesson you learned from a difficult day",
        "A simple thing that brought you joy"
    };

    public GratitudeActivity()
        : base("Gratitude Activity",
               "Notice the good things in your life, including the small things that are easy to overlook.")
    {
    }

    protected override void PerformActivity()
    {
        Console.WriteLine("\nA few ideas to get you started:");
        foreach (string idea in _ideas)
        {
            Console.WriteLine("- " + idea);
        }

        Console.WriteLine("\nWrite down three things you appreciate today.");
        List<string> gratitudeItems = new List<string>();

        for (int i = 1; i <= 3; i++)
        {
            Console.Write($"Gratitude {i}: ");
            string answer = Console.ReadLine() ?? "";

            while (string.IsNullOrWhiteSpace(answer))
            {
                Console.Write("Please enter something you appreciate: ");
                answer = Console.ReadLine() ?? "";
            }

            gratitudeItems.Add(answer.Trim());
        }

        Console.WriteLine("\nYour gratitude reminders:");
        for (int i = 0; i < gratitudeItems.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {gratitudeItems[i]}");
        }

        Console.WriteLine("\nCarry one of these thoughts into the rest of your day.");
    }
}
