Console.WriteLine("Welcome to the Number Guessing Game!\n" +
"I'm thinking of a number between 1 and 100.\n" +
"You have 5 chances to guess the correct number.\n\n");

while (true)
{
    Random random = new();
    int randomNumber = random.Next(1, 101); // This generates a random number between 1 and 100

    Console.WriteLine("Please select the difficulty level:\n" +
    "1. Easy (10 chances)\n" +
    "2. Medium (5 chances)\n" +
    "3. Hard (3 chances)\n");

    Console.WriteLine("Enter your choice:");
    string? difficultyResponse = Console.ReadLine();
    if (difficultyResponse == null || int.Parse(difficultyResponse.Trim()) < 1 || int.Parse(difficultyResponse.Trim())> 3)
    {
        Console.WriteLine("Bad response, going back");
        return;
    }

    int difficultyNumber = int.Parse(difficultyResponse.Trim());

    int triesNumber = 0;

    switch (difficultyNumber)
    {
        case 1:
            Console.WriteLine("Wonderful you have selected the Easy difficulty so I guess that you're casual");
            triesNumber = 10;
            break;
        case 2:
            Console.WriteLine("Great you have selected the Medium difficulty");
            triesNumber = 5;
            break;
        case 3:
            Console.WriteLine("Ouh, you have selected the Hard difficulty so i guess that you're a tryhard");
            triesNumber = 3;
            break;
    }

    Console.WriteLine("Let's start the game!");

    for (int i = 0; i < triesNumber; i++)
    {
        Console.WriteLine("Enter your guess:");
        string? guessString = Console.ReadLine();
        int guess = 0;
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
        }else if(guess == randomNumber)
        {
            Console.WriteLine($"Congratulations! You guessed the correct number in {i++} attempts.");
            break;
        }

        if(i == triesNumber++)
        {
            Console.WriteLine("I'm sorry, you lost");
        }

        Console.WriteLine("Do you want to play again? \nType \"y\" if yes or any other thing if not");

        if(Console.ReadLine().Trim() == "y")
        {
            
        }
    }
}
