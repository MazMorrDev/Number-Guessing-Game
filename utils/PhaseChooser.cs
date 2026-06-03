using System.Diagnostics;

namespace NumberGuessingGame;

public class PhaseChooser(RecordService recordService)
{
    private readonly RecordService _recordService = recordService;
    public int? ChooseDifficulty()
    {
        Console.WriteLine("Please select the difficulty level:\n" +
            "1. Easy (10 chances)\n" +
            "2. Medium (5 chances)\n" +
            "3. Hard (3 chances)\n");

        Console.WriteLine("Enter your choice:");
        string? difficultyResponse = Console.ReadLine();
        if (difficultyResponse == null || int.Parse(difficultyResponse.Trim()) < 1 || int.Parse(difficultyResponse.Trim()) > 3)
        {
            ErrorHandler.Alert("Bad response, going back");
            return null;
        }

        int difficultyNumber = int.Parse(difficultyResponse.Trim());

        switch (difficultyNumber)
        {
            case 1:
                ErrorHandler.Warning("Wonderful you have selected the Easy difficulty so I guess that you're casual");
                return 10;
            case 2:
                ErrorHandler.Warning("Great you have selected the Medium difficulty");
                return 5;
            case 3:
                ErrorHandler.Warning("Ouh, you have selected the Hard difficulty so I guess that you're a tryhard");
                return 3;
            default: return 10; // In case that there is any non knowed case
        }
    }

    public void StartGame(int? triesNumber, int randomNumber)
    {
        Stopwatch stopwatch = new();
        stopwatch.Start();
        var difficulty = triesNumber switch
        {
            10 => Difficulty.Easy,
            5 => Difficulty.Medium,
            3 => Difficulty.Hard,
            _ => Difficulty.Medium,
        };
        Console.WriteLine($"\nLet's start the game!");

        EndLoop(triesNumber, randomNumber, stopwatch, difficulty);
    }

    public void EndLoop(int? triesNumber, int randomNumber, Stopwatch stopwatch, Difficulty difficulty)
    {
        for (int i = 0; i < triesNumber; i++)
        {
            Console.WriteLine($"\nEnter your guess:");
            string? guessString = Console.ReadLine();
            int guess;
            if (guessString == null || int.Parse(guessString.Trim()) > 100 || int.Parse(guessString.Trim()) < 1)
            {
                ErrorHandler.Alert("Bad response, going back");
                return;
            }
            guess = int.Parse(guessString.Trim());

            if (guess < randomNumber)
            {
                Console.WriteLine($"Incorrect! The number is greater than {guess}.");
            }
            if (guess > randomNumber)
            {
                Console.WriteLine($"Incorrect! The number is less than {guess}.");
            }
            if (guess == randomNumber)
            {
                ErrorHandler.Warning($"Congratulations! You guessed the correct number in {i++} attempts.");
                stopwatch.Stop();
                ConsoleWriter.WriteWithFontColor($"Time: {stopwatch.Elapsed.Seconds} seconds", ConsoleColor.Green);
                _recordService.CreateRecord(i, stopwatch, difficulty);
                return;
            }
            if (i + 1 == triesNumber)
            {
                ErrorHandler.Alert("I'm sorry, you have lost\n");
                return;
            }
        }
    }
}
