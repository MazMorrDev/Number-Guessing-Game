using NumberGuessingGame;

Console.WriteLine("Welcome to the Number Guessing Game!\n" +
"I'm thinking of a number between 1 and 100.\n" +
"You have 5 chances to guess the correct number.\n\n");

while (true)
{
    Random random = new();
    int randomNumber = random.Next(1, 101); // This generates a random number between 1 and 100

    int triesNumber = FlowChooser.ChooseDifficulty();

    FlowChooser.StartGame(triesNumber, randomNumber);

    Console.WriteLine("Do you want to play again? \nType \"n\" if not or any other thing if yes");
    if (Console.ReadLine() == "n") break;
}

