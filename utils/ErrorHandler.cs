namespace NumberGuessingGame;

public static class ErrorHandler
{
    public static void Warning(string text)
    {
        ConsoleWriter.WriteWithFontColor(text, ConsoleColor.Yellow);
    }

    public static void Alert(string text)
    {
        ConsoleWriter.WriteWithFontColor(text, ConsoleColor.Red);
    }
}
