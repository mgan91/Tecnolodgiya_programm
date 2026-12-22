namespace ConsoleApp1;

public static class ConsoleInput
{
    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        string? line  = Console.ReadLine();
        if (line == null) Environment.Exit(0);
        return line.Trim();
    }

    public static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            if (int.TryParse(ReadText(prompt), out int value) &&
                value >= min && value <= max) return value;
            Console.WriteLine($"вввведи число от {min} до {max}");

        }
    }
}