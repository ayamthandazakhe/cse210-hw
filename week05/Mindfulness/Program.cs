using System;

class Program
{
    static void Main()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("=================================");
            Console.WriteLine("      MINDFULNESS PROGRAM");
            Console.WriteLine("=================================");
            Console.WriteLine("1. Breathing Activity");
            Console.WriteLine("2. Reflection Activity");
            Console.WriteLine("3. Listing Activity");
            Console.WriteLine("4. Gratitude Activity");
            Console.WriteLine("5. View Progress Dashboard");
            Console.WriteLine("6. Quit");
            Console.Write("\nChoose an option: ");

            string choice = Console.ReadLine() ?? "";
            Activity activity = null;

            switch (choice)
            {
                case "1": activity = new BreathingActivity(); break;
                case "2": activity = new ReflectionActivity(); break;
                case "3": activity = new ListingActivity(); break;
                case "4": activity = new GratitudeActivity(); break;
                case "5":
                    ActivityTracker.ShowDashboard();
                    break;
                case "6":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid choice. Press Enter to try again.");
                    Console.ReadLine();
                    break;
            }

            if (activity != null)
                activity.Run();
        

        Console.WriteLine("\nThank you for using the Mindfulness Program!");
    }
}
