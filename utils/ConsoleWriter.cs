namespace NumberGuessingGame;

public static class ConsoleWriter
{
    public static void WriteWithFontColor(string text, ConsoleColor color)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static void WriteWithBackColor(string text, ConsoleColor color)
    {
        Console.BackgroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
