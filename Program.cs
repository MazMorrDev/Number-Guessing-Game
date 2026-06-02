using System.Diagnostics;
using NumberGuessingGame;

Console.WriteLine("Welcome to the Number Guessing Game!\n" +
"I'm thinking of a number between 1 and 100.\n" +
"You have a number of chances to guess the correct number in depends of the difficulty that you choose.\n\n");

while (true)
{
    Random random = new();
    int randomNumber = random.Next(1, 101); // This generates a random number between 1 and 100

    int? triesNumber = PhaseChooser.ChooseDifficulty();
    if (triesNumber == null) return;

    PhaseChooser.StartGame(triesNumber, randomNumber);

    Console.WriteLine("\nDo you want to play again? \nType \"n\" if not or press Enter key to play again.");
    if (Console.ReadLine() == "n") return;
}

