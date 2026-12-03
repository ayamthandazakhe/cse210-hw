using System;
using System.IO;

static class SessionLogger
{
    private const string FileName = "session-log.txt";

    public static void Save(string activityName, int duration)
    {
        string line = $"{DateTime.Now:yyyy-MM-dd HH:mm} | {activityName} | {duration} minute(s)";

        try
        {
            File.AppendAllText(FileName, line + Environment.NewLine);
            Console.WriteLine("(Your session was added to session-log.txt.)");
        }
        catch (IOException)
        {
            Console.WriteLine("The session could not be saved, but the activity was completed.");
        }
        catch (UnauthorizedAccessException)
        {
            Console.WriteLine("The program does not have permission to save the session log.");
        }
    }
}
