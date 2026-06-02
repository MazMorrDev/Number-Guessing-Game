namespace NumberGuessingGame;

public static class FlowChooser
{
    public static int ChooseDifficulty()
    {
        Console.WriteLine("Please select the difficulty level:\n" +
            "1. Easy (10 chances)\n" +
            "2. Medium (5 chances)\n" +
            "3. Hard (3 chances)\n");

        Console.WriteLine("Enter your choice:");
        string? difficultyResponse = Console.ReadLine();
        if (difficultyResponse == null || int.Parse(difficultyResponse.Trim()) < 1 || int.Parse(difficultyResponse.Trim()) > 3)
        {
            Console.WriteLine("Bad response, going back");
            ChooseDifficulty();
        }

#pragma warning disable CS8602 // Dereference of a possibly null reference.
        int difficultyNumber = int.Parse(difficultyResponse.Trim());
#pragma warning restore CS8602 // Dereference of a possibly null reference.

        switch (difficultyNumber)
        {
            case 1:
                Console.WriteLine("Wonderful you have selected the Easy difficulty so I guess that you're casual");
                return 10;
            case 2:
                Console.WriteLine("Great you have selected the Medium difficulty");
                return 5;
            case 3:
                Console.WriteLine("Ouh, you have selected the Hard difficulty so i guess that you're a tryhard");
                return 3;
            default: return 5; // In case that there is any non knowed case
        }
    }

    public static void StartGame(int triesNumber, int randomNumber)
    {
            Console.WriteLine("Let's start the game!");

    for (int i = 0; i < triesNumber; i++)
    {
        Console.WriteLine("Enter your guess:");
        string? guessString = Console.ReadLine();
        int guess;
        if (guessString == null || int.Parse(guessString.Trim()) > 100 || int.Parse(guessString.Trim()) < 1)
        {
            Console.WriteLine("Bad response, going back");
            return;
        }
        guess = int.Parse(guessString.Trim());

        if (guess < randomNumber)
        {
            Console.WriteLine($"Incorrect! The number is greater than {guess}.");
        }
        else if (guess > randomNumber)
        {
            Console.WriteLine($"Incorrect! The number is less than {guess}.");
        }
        else if (guess == randomNumber)
        {
            Console.WriteLine($"Congratulations! You guessed the correct number in {i++} attempts.");
            break;
        }

        if (i == triesNumber++)
        {
            Console.WriteLine("I'm sorry, you lost");
        }
    }
    }
}
