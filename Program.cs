using NumberGuessingGame;

Console.WriteLine("Welcome to the Number Guessing Game!\n" +
"I'm thinking of a number between 1 and 100.\n" +
"You have 5 chances to guess the correct number.\n\n");

while (true)
{
    Random random = new();
    int randomNumber = random.Next(1, 101); // This generates a random number between 1 and 100

    int triesNumber = FlowChooser.ChooseDifficulty();
    Console.WriteLine(triesNumber);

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

    Console.WriteLine("Do you want to play again? \nType \"y\" if yes or any other thing if not");

    if (Console.ReadLine() != "y")
    {

    }
}

